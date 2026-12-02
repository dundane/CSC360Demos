using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSC360DemoDesignPatterns.State {
    public class EightTrack : IBoomBoxSource {
        public string PlayMuisc() {
            string url = @"https://open.spotify.com/track/5BKKy9fIJL5uM9fz1SnqyP?si=371c8325ff114316";

            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });

            return "Song song I don't know the lyrics";
        }

        public string Source() {
            return "MP3 Player";
        }
    }
}
