using System.Runtime.InteropServices;

namespace Big3.Hitbase.MediaRipper
{
    /// <summary>
    /// Formatkennungen für <see cref="WaveFormat.wFormatTag"/> (WAVE_FORMAT_* aus dem Windows SDK).
    /// </summary>
    public enum WaveFormats
    {
        Pcm = 1
    }

    /// <summary>
    /// Beschreibt ein Audioformat. Reihenfolge, Typen und Namen der Felder entsprechen der
    /// Windows-Struktur WAVEFORMATEX, da die Klasse an native Funktionen übergeben wird.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public class WaveFormat
    {
        public short wFormatTag;
        public short nChannels;
        public int nSamplesPerSec;
        public int nAvgBytesPerSec;
        public short nBlockAlign;
        public short wBitsPerSample;
        public short cbSize;

        /// <summary>
        /// Leeres Format, dessen Felder der Aufrufer selbst füllt.
        /// </summary>
        public WaveFormat()
        {
        }

        /// <summary>
        /// Unkomprimiertes PCM-Format.
        /// </summary>
        /// <param name="samplesPerSecond">Abtastrate in Hz, z.B. 44100</param>
        /// <param name="bitsPerSample">Bits pro Abtastwert, z.B. 16</param>
        /// <param name="channelCount">Anzahl der Kanäle, z.B. 2 für Stereo</param>
        public WaveFormat(int samplesPerSecond, int bitsPerSample, int channelCount)
        {
            int bytesPerSample = bitsPerSample / 8;
            int bytesPerFrame = bytesPerSample * channelCount;

            this.wFormatTag = (short)WaveFormats.Pcm;
            this.nChannels = (short)channelCount;
            this.nSamplesPerSec = samplesPerSecond;
            this.wBitsPerSample = (short)bitsPerSample;
            this.nBlockAlign = (short)bytesPerFrame;
            this.nAvgBytesPerSec = samplesPerSecond * bytesPerFrame;
        }
    }
}
