using CommunityToolkit.WinUI;
using System;
using System.Threading.Tasks;
using Windows.System;
using Yugen.Mosaic.Uwp.Interfaces;
using Yugen.Mosaic.Uwp.Views.Dialogs;
using Yugen.Toolkit.Uwp.Helpers;

namespace Yugen.Mosaic.Uwp.Services
{
    public class WhatsNewDisplayService : IWhatsNewDisplayService
    {
        private bool isShown = false;

        public async Task ShowIfAppropriateAsync()
        {
            var dispatcherQueue = DispatcherQueue.GetForCurrentThread();

			if (SystemInfoHelper.IsAppUpdated && !isShown)
			{
                isShown = true;
                await dispatcherQueue.EnqueueAsync(async () =>
                {
                    var dialog = new WhatsNewDialog();
                    await dialog.ShowAsync();
                });
            }
        }
    }
}