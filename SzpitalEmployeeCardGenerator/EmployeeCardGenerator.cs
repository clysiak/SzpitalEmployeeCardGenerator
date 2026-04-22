using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

public static class EmployeeCardGenerator
{
	private const double CardWidthMm = 85.60;
	private const double CardHeightMm = 53.98;
	private const int Dpi = 300;

	public static byte[] GenerateCardBmpBytes(string firstName, string lastName, string position, string workplace, string logoPath)
	{
		if (string.IsNullOrWhiteSpace(firstName))
			throw new ArgumentException("Imie nie moze byc puste.", nameof(firstName));
		if (string.IsNullOrWhiteSpace(lastName))
			throw new ArgumentException("Nazwisko nie moze byc puste.", nameof(lastName));
		if (string.IsNullOrWhiteSpace(position))
			throw new ArgumentException("Stanowisko nie moze byc puste.", nameof(position));
		if (string.IsNullOrWhiteSpace(workplace))
			throw new ArgumentException("Miejsce pracy nie moze byc puste.", nameof(workplace));
		if (string.IsNullOrWhiteSpace(logoPath))
			throw new ArgumentException("Sciezka do logo nie moze byc pusta.", nameof(logoPath));
		if (!File.Exists(logoPath))
			throw new FileNotFoundException("Nie znaleziono pliku logo.", logoPath);

		int widthPx = MmToPx(CardWidthMm, Dpi);
		int heightPx = MmToPx(CardHeightMm, Dpi);

		using var card = new Bitmap(widthPx, heightPx, PixelFormat.Format24bppRgb);
		card.SetResolution(Dpi, Dpi);

		using (var g = Graphics.FromImage(card))
		{
			g.SmoothingMode = SmoothingMode.AntiAlias;
			g.InterpolationMode = InterpolationMode.HighQualityBicubic;
			g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

			DrawBase(g);
			DrawLogo(g, widthPx, heightPx, logoPath);
			DrawText(g, widthPx, heightPx, firstName, lastName, position, workplace);
			DrawBorder(g, widthPx, heightPx);
		}

		using var stream = new MemoryStream();
		card.Save(stream, ImageFormat.Bmp);

		return stream.ToArray();
	}

	private static void DrawBase(Graphics g)
	{
		g.Clear(Color.White);
	}

	private static void DrawLogo(Graphics g, int widthPx, int heightPx, string logoPath)
	{
		int horizontalPadding = (int)(widthPx * 0.045);
		int topPadding = (int)(heightPx * 0.04);
		int maxLogoHeight = (int)(heightPx * 0.364);
		var logoArea = new Rectangle(
			horizontalPadding,
			topPadding,
			widthPx - (horizontalPadding * 2),
			maxLogoHeight);

		using var logo = Image.FromFile(logoPath);

		// Trim a thin strip on the right edge to avoid rendering artifacts from source logos.
		int sourceWidth = (int)Math.Round(logo.Width * 0.985);
		var sourceRect = new Rectangle(0, 0, sourceWidth, logo.Height);

		float scale = Math.Min(
			logoArea.Width / (float)sourceRect.Width,
			logoArea.Height / (float)sourceRect.Height);

		int drawWidth = (int)Math.Round(sourceRect.Width * scale);
		int drawHeight = (int)Math.Round(sourceRect.Height * scale);
		int drawX = logoArea.X + ((logoArea.Width - drawWidth) / 2);
		int drawY = logoArea.Y + ((logoArea.Height - drawHeight) / 2);

		var logoRect = new Rectangle(drawX, drawY, drawWidth, drawHeight);
		g.DrawImage(logo, logoRect, sourceRect, GraphicsUnit.Pixel);
	}

	private static void DrawText(Graphics g, int widthPx, int heightPx, string firstName, 
                                        string lastName, string position, string workplace)
	{
		int horizontalPadding = (int)(widthPx * 0.055);
		int textTop = (int)(heightPx * 0.37);
		int textWidth = widthPx - (horizontalPadding * 2);
		int gapAfterDepartment = (int)(heightPx * 0.012);
		int gapNameToPosition = -(int)(heightPx * 0.06);

		var departmentRect = new RectangleF(horizontalPadding, textTop, textWidth, heightPx * 0.18f);

		var fullNameRect = new RectangleF(horizontalPadding, departmentRect.Bottom + gapAfterDepartment, 
                                                textWidth, heightPx * 0.245f);

		var positionRect = new RectangleF(horizontalPadding, fullNameRect.Bottom + gapNameToPosition, 
                                                textWidth, heightPx * 0.16f);

		using var departmentBrush = new SolidBrush(Color.FromArgb(45, 64, 90));
		using var mainTextBrush = new SolidBrush(Color.FromArgb(20, 22, 26));
		using var format = new StringFormat
		{
			Alignment = StringAlignment.Center,
			LineAlignment = StringAlignment.Center,
			Trimming = StringTrimming.EllipsisCharacter,
			FormatFlags = StringFormatFlags.NoWrap
		};

		DrawAutoFitSingleLine(g, workplace, FontFamily.GenericSansSerif, FontStyle.Bold, 
                                    54, 33, departmentRect, departmentBrush, format);
		DrawAutoFitSingleLine(g, $"{firstName} {lastName}", FontFamily.GenericSansSerif, FontStyle.Bold, 
                                    70, 40, fullNameRect, mainTextBrush, format);
		DrawAutoFitSingleLine(g, position, FontFamily.GenericSansSerif, FontStyle.Regular, 
                                    44, 25, positionRect, mainTextBrush, format);
	}

	private static void DrawAutoFitSingleLine(Graphics g, string text, FontFamily family, 
                                                    FontStyle style, float maxSize, float minSize, 
                                                    RectangleF bounds, Brush brush, StringFormat format)
	{
		for (float size = maxSize; size >= minSize; size -= 1f)
		{
			using var font = new Font(family, size, style, GraphicsUnit.Pixel);
			var measured = g.MeasureString(text, font, new SizeF(bounds.Width, bounds.Height), format);

			if (measured.Width <= bounds.Width && measured.Height <= bounds.Height)
			{
				g.DrawString(text, font, brush, bounds, format);
				return;
			}
		}

		using var fallbackFont = new Font(family, minSize, style, GraphicsUnit.Pixel);

		g.DrawString(text, fallbackFont, brush, bounds, format);
	}

	private static void DrawBorder(Graphics g, int widthPx, int heightPx)
	{
		using var borderPen = new Pen(Color.FromArgb(58, 70, 82), 2);
		g.DrawRectangle(borderPen, 1, 1, widthPx - 2, heightPx - 2);
	}

	private static int MmToPx(double millimeters, int dpi)
	{
		return (int)Math.Round((millimeters / 25.4) * dpi);
	}
}
