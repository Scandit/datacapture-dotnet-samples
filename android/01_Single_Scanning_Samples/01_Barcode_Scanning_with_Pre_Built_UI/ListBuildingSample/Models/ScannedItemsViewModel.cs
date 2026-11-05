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

using AndroidX.Lifecycle;

namespace ListBuildingSample.Models
{
    /// <summary>
    /// Holds the scanned items outside of the activity instance. A configuration change such as a
    /// device rotation destroys and recreates MainActivity, so items kept in an activity field
    /// would be lost. This view model is retained across that recreation and is cleared only once
    /// the activity finishes for good.
    /// </summary>
    public class ScannedItemsViewModel : ViewModel
    {
        /// <summary>
        /// The scanned items, in scan order. Presented by ResultListAdapter, which mutates it
        /// through AddListItem/ClearResults.
        /// </summary>
        public IList<ListItem> Items { get; } = new List<ListItem>();
    }
}
