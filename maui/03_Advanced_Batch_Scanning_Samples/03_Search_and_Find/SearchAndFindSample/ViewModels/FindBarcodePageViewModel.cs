/*
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 * http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

using Scandit.DataCapture.Barcode.Data;
using Scandit.DataCapture.Barcode.Find.Capture;
using Scandit.DataCapture.Barcode.Find.UI;
using Scandit.DataCapture.Core.Capture;

namespace SearchAndFindSample.ViewModels;

public class FindBarcodePageViewModel : BaseViewModel
{
    private readonly FindDataCaptureManager findCaptureManager = FindDataCaptureManager.Instance;

    public DataCaptureContext DataCaptureContext { get; } = DataCaptureManager.Instance.DataCaptureContext;

    public BarcodeFind BarcodeFind { get; } = FindDataCaptureManager.Instance.BarcodeFind;

    /// <summary>
    /// With the BarcodeFindViewSettings, we can define haptic and sound feedback,
    /// as well as change the visual feedback for found barcodes.
    /// </summary>
    public BarcodeFindViewSettings ViewSettings { get; private set; }

    public FindBarcodePageViewModel(Symbology symbology, string data)
    {
        this.ViewSettings = new BarcodeFindViewSettings();

        // We change the barcode batch settings to enable only the previously scanned symbology.
        this.findCaptureManager.SetupForSymbology(symbology);

        // We set up the list of searched items.
        this.findCaptureManager.SetupSearchedItems(data);
    }

    public void DisableMode()
    {
        this.IsActive = false;
    }

    public void EnableMode()
    {
        this.IsActive = true;
    }

    /// <remarks>
    /// iOS only: the iOS BarcodeFindView exposes no lifecycle methods, so the mode is driven
    /// directly here. On Android the searching state is owned by the view and FindBarcodePage
    /// routes the application lifecycle through BarcodeFindView.OnPause/OnResume instead -
    /// starting the mode here would resume the camera even when the user had paused it.
    /// </remarks>
    public override Task ResumeAsync()
    {
#if __IOS__
        this.BarcodeFind.Start();
#endif
        return Task.CompletedTask;
    }

    /// <remarks>
    /// iOS only, for the same reason as <see cref="ResumeAsync"/>: on Android FindBarcodePage
    /// pauses the view instead, which keeps the state the user had set.
    /// </remarks>
    public override Task SleepAsync()
    {
#if __IOS__
        this.BarcodeFind.Pause();
#endif
        return Task.CompletedTask;
    }
}
