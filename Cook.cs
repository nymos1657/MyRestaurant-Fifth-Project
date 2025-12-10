using System;
using System.Threading;
using System.Threading.Tasks;

namespace MyRes
{
    public class Cook
    {
        private static SemaphoreSlim semaphore = new SemaphoreSlim(2);

        public async Task PrepareAsync(TableRequests requests)
        {
            await semaphore.WaitAsync();
            try
            {
                foreach (var chicken in requests.Get<ChickenOrder>())
                {
                    chicken.Obtain();
                    chicken.CutUp();
                    await Task.Delay(500);
                    chicken.Cook();
                }

                foreach (var egg in requests.Get<EggOrder>())
                {
                    egg.Obtain();
                    egg.Crack();
                    egg.DiscardShell();
                    await Task.Delay(300);
                    egg.Cook();
                    egg.Dispose();
                }
            }
            finally
            {
                semaphore.Release();
            }
        }
    }
}
