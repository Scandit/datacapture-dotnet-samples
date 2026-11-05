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

using Microsoft.Maui.Platform;
using MatrixScanBubblesSample.Views;
using Scandit.DataCapture.Barcode.Batch.Data;
using Scandit.DataCapture.Barcode.Batch.UI.Overlay;

namespace MatrixScanBubblesSample.ViewModels
{
    public partial class MainPageViewModel
    {
        #region IBarcodeBatchAdvancedOverlay
        public UIKit.UIView? ViewForTrackedBarcode(BarcodeBatchAdvancedOverlay overlay, TrackedBarcode trackedBarcode)
        {
            // MainPage supplies the context before it attaches this listener to the overlay, so this
            // should never happen. Skip the bubble rather than throw if that ordering ever changes.
            if (this.MauiContext is null)
            {
                return null;
            }

            var identifier = trackedBarcode.Identifier;

            if (!this.overlays.TryGetValue(identifier, out var stockOverlay))
            {
                // Get the information you want to show from your back end system/database.
                stockOverlay = new StockOverlay(trackedBarcode.Barcode.Data, this.shelfCount, this.backRoom);
                this.overlays[identifier] = stockOverlay;
            }

            stockOverlay.IsVisible = !this.ShouldHideOverlay?.Invoke(trackedBarcode) ?? true;

            // Always pass the same MauiContext instance. Passing a new one rebuilds the handler and
            // removes the tap gesture recognizer from the bubble already on screen - see
            // MainPageViewModel.MauiContext.
            var nativeView = stockOverlay.ToPlatform(this.MauiContext);

            // The bubble is not part of the MAUI visual tree, so MAUI never measures or arranges it.
            // Do it ourselves, then give the native view a matching frame: iOS discards touches that
            // fall outside a view's bounds, and the overlay's Fraction offset is computed from this
            // view's own height.
            ((IView)stockOverlay).Measure(BubbleWidth, BubbleHeight);
            ((IView)stockOverlay).Arrange(new Rect(0, 0, BubbleWidth, BubbleHeight));
            nativeView.Frame = new CoreGraphics.CGRect(0, 0, BubbleWidth, BubbleHeight);

            return nativeView;
        }
        #endregion
    }
}
