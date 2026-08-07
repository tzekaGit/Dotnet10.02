using Dotnet10.Application.Common.Interfaces;

namespace Dotnet10.Application.Common.Configuration
{
    public partial class Settings : ISettings
    {
        public Settings()
        {
            //IgnoreLogWordlist = new List<string>();
        }


        /// <summary>
        /// Gets or sets a value indicating whether to display a warning if java-script is disabled
        /// </summary>
        public bool JavaScriptDisabledWarning { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether 404 errors (page or file not found) should be logged
        /// </summary>
        public bool Log404Errors { get; set; }

    }
}
