using System.Drawing;
using System.IO;

namespace BrightIdeasSoftware.Properties
{
    /// <summary>
    /// Bitmaps built from the PNG bytes stored in Resources.resx.
    /// The images are stored as byte[] rather than System.Drawing.Bitmap so that
    /// reading them never goes through BinaryFormatter, which has been removed from
    /// .NET 9+ (Vault 2026.4 hosts .NET Framework plugins on .NET 10).
    /// </summary>
    internal static class ResourceImages
    {
        private static Bitmap columnFilterIndicator;

        internal static Bitmap SortAscending { get { return FromBytes(Resources.SortAscending); } }

        internal static Bitmap SortDescending { get { return FromBytes(Resources.SortDescending); } }

        internal static Bitmap ClearFiltering { get { return FromBytes(Resources.ClearFiltering); } }

        internal static Bitmap Filtering { get { return FromBytes(Resources.Filtering); } }

        /// <summary>
        /// Cached because HeaderControl reads it on every header paint.
        /// </summary>
        internal static Bitmap ColumnFilterIndicator
        {
            get
            {
                if (columnFilterIndicator == null)
                    columnFilterIndicator = FromBytes(Resources.ColumnFilterIndicator);
                return columnFilterIndicator;
            }
        }

        private static Bitmap FromBytes(byte[] bytes)
        {
            if (bytes == null)
                return null;
            // GDI+ requires the stream to stay open for the lifetime of an image created
            // from it, so copy into a stand-alone Bitmap and release the stream.
            using (MemoryStream stream = new MemoryStream(bytes))
            using (Image image = Image.FromStream(stream))
                return new Bitmap(image);
        }
    }
}
