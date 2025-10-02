using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

public static class IconMaker {

    private static readonly int[] DefaultSizes = { 16, 32, 48, 64, 128, 256, 512 };

    // Core method: create icon bytes from Bitmap with custom sizes and aspect ratio option
    public static byte[] CreateMultiIcon(Bitmap bmp, bool maintainAspectRatio = true, params int[] sizes) {
		if (sizes == null || sizes.Length == 0) {
			sizes = DefaultSizes;
		}

        using (MemoryStream ms = new MemoryStream())
        using (BinaryWriter bw = new BinaryWriter(ms)) {
            bw.Write((short)0);   // reserved
            bw.Write((short)1);   // type 1 = icon
            bw.Write((short)sizes.Length);

            long dirPos = ms.Position;
            bw.Seek(sizes.Length * 16, SeekOrigin.Current);

            int imageOffset = (int)ms.Position;

            for (int i = 0; i < sizes.Length; i++) {
                int size = sizes[i];
                using (Bitmap resized = ResizeImage(bmp, size, maintainAspectRatio))
                using (MemoryStream pngStream = new MemoryStream()) {
                    resized.Save(pngStream, ImageFormat.Png);
                    byte[] pngBytes = pngStream.ToArray();

                    long curPos = ms.Position;
                    ms.Seek(dirPos + i * 16, SeekOrigin.Begin);
                    bw.Write((byte)(size == 256 ? 0 : size));
                    bw.Write((byte)(size == 256 ? 0 : size));
                    bw.Write((byte)0); // colors
                    bw.Write((byte)0); // reserved
                    bw.Write((short)1); // planes
                    bw.Write((short)32); // bit count
                    bw.Write(pngBytes.Length);
                    bw.Write(imageOffset);
                    ms.Seek(curPos, SeekOrigin.Begin);

                    bw.Write(pngBytes);
                    imageOffset += pngBytes.Length;
                }
            }

            return ms.ToArray();
        }
    }

    // Resize helper: maintains aspect ratio and centers the image in square canvas
    private static Bitmap ResizeImage(Bitmap src, int targetSize, bool maintainAspectRatio) {
        if (!maintainAspectRatio)
            return new Bitmap(src, new Size(targetSize, targetSize));

        int width, height;
        float ratio = Math.Min((float)targetSize / src.Width, (float)targetSize / src.Height);
        width = (int)(src.Width * ratio);
        height = (int)(src.Height * ratio);

        Bitmap dest = new Bitmap(targetSize, targetSize, PixelFormat.Format32bppArgb);
        using (Graphics g = Graphics.FromImage(dest)) {
            g.Clear(Color.Transparent);
            int x = (targetSize - width) / 2;
            int y = (targetSize - height) / 2;
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.DrawImage(src, x, y, width, height);
        }
        return dest;
    }

    // Overloads for Image and file paths
    public static byte[] CreateMultiIcon(Image img, bool maintainAspectRatio = true, params int[] sizes) {
        using (Bitmap bmp = new Bitmap(img)) {
            return CreateMultiIcon(bmp, maintainAspectRatio, sizes);
        }
    }

    public static byte[] CreateMultiIcon(string filePath, bool maintainAspectRatio = true, params int[] sizes) {
        using (Image img = Image.FromFile(filePath)) {
            return CreateMultiIcon(img, maintainAspectRatio, sizes);
        }
    }

    // Save methods
    public static void SaveMultiIcon(string inputFile, string outputFile, bool maintainAspectRatio = true, params int[] sizes) {
        byte[] icoBytes = CreateMultiIcon(inputFile, maintainAspectRatio, sizes);
        File.WriteAllBytes(outputFile, icoBytes);
    }

    public static void SaveMultiIcon(Image img, string outputFile, bool maintainAspectRatio = true, params int[] sizes) {
        byte[] icoBytes = CreateMultiIcon(img, maintainAspectRatio, sizes);
        File.WriteAllBytes(outputFile, icoBytes);
    }

    public static void SaveMultiIcon(Bitmap bmp, string outputFile, bool maintainAspectRatio = true, params int[] sizes) {
        byte[] icoBytes = CreateMultiIcon(bmp, maintainAspectRatio, sizes);
        File.WriteAllBytes(outputFile, icoBytes);
    }
}
