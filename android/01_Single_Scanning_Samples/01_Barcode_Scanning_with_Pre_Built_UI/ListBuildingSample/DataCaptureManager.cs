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
using Scandit.DataCapture.Barcode.Spark.Capture;
using Scandit.DataCapture.Core.Capture;

namespace ListBuildingSample
{
    internal class DataCaptureManager
    {
        private static readonly Lazy<DataCaptureManager> instance = new Lazy<DataCaptureManager>(() => new DataCaptureManager(), LazyThreadSafetyMode.PublicationOnly);

        public DataCaptureContext DataCaptureContext { get; }
        public SparkScan SparkScan { get; }

        // Exposed so activities can subscribe/unsubscribe per their own lifecycle (OnResume/
        // OnPause) without ever touching the underlying SparkScan.BarcodeScanned event directly —
        // that event is subscribed to exactly once for the process, below.
        public event EventHandler<SparkScanEventArgs>? BarcodeScanned;

        public static DataCaptureManager Instance
        {
            get { return instance.Value; }
        }

        private DataCaptureManager()
        {
            this.DataCaptureContext = DataCaptureContext.ForLicenseKey(MainActivity.SCANDIT_LICENSE_KEY);

            // The spark scan process is configured through SparkScan settings
            // which are then applied to the spark scan instance that manages the spark scan.
            SparkScanSettings settings = new SparkScanSettings();

            // The settings instance initially has all types of barcodes (symbologies) disabled.
            // For the purpose of this sample we enable a very generous set of symbologies.
            // In your own app ensure that you only enable the symbologies that your app requires
            // as every additional enabled symbology has an impact on processing times.
            HashSet<Symbology> symbologies = new()
            {
                Symbology.Ean13Upca,
                Symbology.Ean8,
                Symbology.Upce,
                Symbology.Code39,
                Symbology.Code128,
                Symbology.InterleavedTwoOfFive
            };
            settings.EnableSymbologies(symbologies);

            // Some linear/1d barcode symbologies allow you to encode variable-length data.
            // By default, the Scandit Data Capture SDK only scans barcodes in a certain length range.
            // If your application requires scanning of one of these symbologies, and the length is
            // falling outside the default range, you may need to adjust the "active symbol counts"
            // for this symbology. This is shown in the following few lines of code for one of the
            // variable-length symbologies.
            settings.GetSymbologySettings(Symbology.Code39).ActiveSymbolCounts =
                new short[] { 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20 };

            // Create new spark scan mode with the settings from above.
            this.SparkScan = new SparkScan(settings);

            // Subscribed exactly once for the lifetime of the process, since this class is a
            // singleton — activities forward through the BarcodeScanned event above instead of
            // touching this subscription themselves.
            this.SparkScan.BarcodeScanned += (sender, args) => this.BarcodeScanned?.Invoke(sender, args);
        }
    }
}
