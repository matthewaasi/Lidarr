using System;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using NzbDrone.Core.Datastore;

namespace NzbDrone.Core.Test.Datastore
{
    [TestFixture]
    public class LazyLoadedConcurrencyFixture
    {
        private static readonly TimeSpan TestTimeout = TimeSpan.FromSeconds(5);

        [Test]
        public async Task should_load_cloned_proxies_for_different_models_concurrently()
        {
            var firstQueryStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            using var releaseFirstQuery = new ManualResetEventSlim();
            var mapping = new LazyLoaded<int, int>(
                (_, id) =>
                {
                    if (id == 1)
                    {
                        firstQueryStarted.SetResult();
                        releaseFirstQuery.Wait();
                    }

                    return id;
                },
                _ => true);

            var first = (LazyLoaded<int, int>)mapping.Clone();
            var second = (LazyLoaded<int, int>)mapping.Clone();
            first.Prepare(null, 1);
            second.Prepare(null, 2);

            var firstLookup = StartLookup(() => first.Value);
            Task<int> secondLookup = null;

            try
            {
                await firstQueryStarted.Task.WaitAsync(TestTimeout);
                secondLookup = StartLookup(() => second.Value);

                Assert.That(await secondLookup.WaitAsync(TestTimeout), Is.EqualTo(2));
                Assert.That(firstLookup.IsCompleted, Is.False);
            }
            finally
            {
                releaseFirstQuery.Set();
                await firstLookup.WaitAsync(TestTimeout);
                if (secondLookup != null)
                {
                    await secondLookup.WaitAsync(TestTimeout);
                }
            }
        }

        [Test]
        public async Task should_load_one_proxy_only_once_for_concurrent_callers()
        {
            var firstQueryStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var secondCallerStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            using var releaseFirstQuery = new ManualResetEventSlim();
            var queryCount = 0;
            var mapping = new LazyLoaded<int, int>(
                (_, id) =>
                {
                    if (Interlocked.Increment(ref queryCount) == 1)
                    {
                        firstQueryStarted.SetResult();
                        releaseFirstQuery.Wait();
                    }

                    return id;
                },
                _ => true);

            var proxy = (LazyLoaded<int, int>)mapping.Clone();
            proxy.Prepare(null, 1);

            var firstLookup = StartLookup(() => proxy.Value);
            Task<int> secondLookup = null;

            try
            {
                await firstQueryStarted.Task.WaitAsync(TestTimeout);
                secondLookup = StartLookup(() =>
                {
                    secondCallerStarted.SetResult();
                    return proxy.Value;
                });
                await secondCallerStarted.Task.WaitAsync(TestTimeout);

                Assert.That(await Task.WhenAny(secondLookup, Task.Delay(100)), Is.Not.SameAs(secondLookup));
            }
            finally
            {
                releaseFirstQuery.Set();
                await firstLookup.WaitAsync(TestTimeout);
                if (secondLookup != null)
                {
                    await secondLookup.WaitAsync(TestTimeout);
                }
            }

            Assert.That(queryCount, Is.EqualTo(1));
        }

        private static Task<int> StartLookup(Func<int> lookup)
        {
            return Task.Factory.StartNew(lookup, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
        }
    }
}
