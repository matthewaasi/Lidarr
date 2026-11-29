using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Lidarr.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using NzbDrone.Core.Exceptions;
using NzbDrone.Core.MediaFiles.LibraryAudit;

namespace Lidarr.Api.V1.Albums
{
    public class LibraryAuditAction
    {
        public string Action { get; set; }
        public string EvidenceKey { get; set; }
    }

    [V1ApiController("libraryaudit")]
    public class LibraryAuditController : Controller
    {
        private readonly ILibraryAuditService _service;

        public LibraryAuditController(ILibraryAuditService service)
        {
            _service = service;
        }

        [HttpGet]
        public object Get(string status = "pending", string kind = "all", int page = 1, int pageSize = 25)
        {
            pageSize = Math.Clamp(pageSize, 1, 100);
            var rows = FilterFindings(status, kind).ToList();
            page = Math.Clamp(page, 1, Math.Max(1, (int)Math.Ceiling(rows.Count / (double)pageSize)));
            return new
            {
                totalRecords = rows.Count,
                page,
                pageSize,
                records = rows.Skip((page - 1) * pageSize).Take(pageSize).Select(x => new
                {
                    x.Id, x.EvidenceKey, x.Kind, x.Status, x.Updated,
                    evidence = JsonConvert.DeserializeObject<AuditEvidence>(x.Evidence)
                })
            };
        }

        [HttpGet("export")]
        public FileContentResult Export(string status = "pending", string kind = "all")
        {
            var findings = FilterFindings(status, kind);
            var csv = new StringBuilder(
                "Finding ID,Type,Status,Last observed,Confidence,Reason,Suggested action,File ID,Artist,File path,File size (bytes),Tag title,Catalog title,File duration (seconds),Catalog duration (seconds),Recording ID,Fingerprint status,Audio recording IDs,Candidate versions (JSON)\r\n");

            foreach (var finding in findings)
            {
                var evidence = JsonConvert.DeserializeObject<AuditEvidence>(finding.Evidence) ?? new AuditEvidence();
                var candidates = JsonConvert.SerializeObject(evidence.Candidates);

                foreach (var file in (evidence.Files ?? new List<AuditFile>()).DefaultIfEmpty())
                {
                    var fields = new object[]
                    {
                        finding.Id, finding.Kind, finding.Status, finding.Updated.ToString("O", CultureInfo.InvariantCulture),
                        evidence.Confidence, evidence.Reason, evidence.SuggestedAction,
                        file?.Id, file?.Artist, file?.Path, file?.Size, file?.TagTitle, file?.CatalogTitle,
                        file?.DurationSeconds, file?.CatalogDurationSeconds, file?.RecordingId, file?.FingerprintStatus,
                        file?.AudioRecordingIds == null ? null : string.Join(", ", file.AudioRecordingIds), candidates
                    };

                    csv.AppendJoin(',', fields.Select(CsvField)).Append("\r\n");
                }
            }

            return File(Encoding.UTF8.GetBytes("\uFEFF" + csv.ToString()), "text/csv; charset=utf-8", "library-audit.csv");
        }

        private static string CsvField(object value)
        {
            var text = Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;
            var trimmed = text.AsSpan().TrimStart();

            // Spreadsheet apps can interpret imported text as formulas.
            if (value is string && (text.StartsWith('\t') || text.StartsWith('\r') || text.StartsWith('\n') ||
                (!trimmed.IsEmpty && trimmed[0] is '=' or '+' or '-' or '@')))
            {
                text = "'" + text;
            }

            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }

        private IEnumerable<LibraryAuditFinding> FilterFindings(string status, string kind)
        {
            if (!new[] { "pending", "ignored", "resolved", "all" }.Contains(status) ||
                !new[] { "version", "duplicate", "errors", "all" }.Contains(kind))
            {
                throw new BadRequestException("Unknown audit filter.");
            }

            return _service.Findings().Where(x => (status == "all" || x.Status == status) &&
                (kind == "all" || x.Kind == kind || (kind == "errors" && x.Kind.EndsWith("Error", StringComparison.Ordinal))));
        }

        [HttpDelete("{id:int}")]
        public object Delete(int id)
        {
            _service.DeleteFindings(new[] { id });
            return new { };
        }

        [HttpDelete("bulk")]
        public object DeleteSelected([FromBody] int[] ids)
        {
            _service.DeleteFindings(ids);
            return new { };
        }

        [HttpDelete("all")]
        public object DeleteAll()
        {
            _service.DeleteAllFindings();
            return new { };
        }

        [HttpPost("deletefiles/preview")]
        public object PreviewFiles([FromBody] AuditFileDeletion selection)
        {
            return _service.PreviewFindingFileDeletion(selection);
        }

        [HttpPost("deletefiles")]
        public object DeleteFiles([FromBody] AuditFileDeletion selection)
        {
            _service.DeleteFindingFiles(selection);
            return new { };
        }

        [HttpPost("{id:int}")]
        public object Decide(int id, [FromBody] LibraryAuditAction action)
        {
            if (action == null || string.IsNullOrWhiteSpace(action.EvidenceKey))
            {
                throw new BadRequestException("The current evidence key is required.");
            }

            _service.Decide(id, action.EvidenceKey, action.Action);
            return new { };
        }
    }
}
