using System.Drawing;
using System.Windows.Forms;

public sealed class MainForm : Form
{
	private readonly TextBox _firstNameTextBox = new() { Width = 240 };
	private readonly TextBox _lastNameTextBox = new() { Width = 240 };
	private readonly TextBox _positionTextBox = new() { Width = 240 };
	private readonly TextBox _workplaceTextBox = new() { Width = 240 };
	private readonly PictureBox _previewPictureBox = new()
	{
		BorderStyle = BorderStyle.FixedSingle,
		SizeMode = PictureBoxSizeMode.Zoom,
		Width = 520,
		Height = 330
	};

	private byte[]? _currentBmpBytes;
	private readonly string _logoPath;

	public MainForm()
	{
		Text = "Generator Karty Pracowniczej";
		StartPosition = FormStartPosition.CenterScreen;
		Width = 900;
		Height = 520;
		FormBorderStyle = FormBorderStyle.FixedDialog;
		MaximizeBox = false;

		_logoPath = Path.Combine(AppContext.BaseDirectory, "assets", "logo.png");

		var generateButton = new Button { Text = "Generuj podglad", Width = 150 };
		var saveButton = new Button { Text = "Zapisz BMP", Width = 150 };

		generateButton.Click += (_, _) => GeneratePreview();
		saveButton.Click += (_, _) => SaveBmp();

		var formLayout = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			ColumnCount = 2,
			RowCount = 1,
			Padding = new Padding(12)
		};
		formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 320));
		formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

		var inputPanel = new FlowLayoutPanel
		{
			Dock = DockStyle.Fill,
			FlowDirection = FlowDirection.TopDown,
			WrapContents = false,
			AutoScroll = true
		};

		inputPanel.Controls.Add(CreateLabeledInput("Imie", _firstNameTextBox));
		inputPanel.Controls.Add(CreateLabeledInput("Nazwisko", _lastNameTextBox));
		inputPanel.Controls.Add(CreateLabeledInput("Stanowisko", _positionTextBox));
		inputPanel.Controls.Add(CreateLabeledInput("Miejsce pracy", _workplaceTextBox));
		inputPanel.Controls.Add(new Label
		{
			Text = "Logo: assets/logo.png",
			AutoSize = true,
			Padding = new Padding(0, 10, 0, 10)
		});
		inputPanel.Controls.Add(generateButton);
		inputPanel.Controls.Add(saveButton);

		var previewPanel = new Panel { Dock = DockStyle.Fill };
		_previewPictureBox.Location = new Point(10, 10);
		previewPanel.Controls.Add(_previewPictureBox);

		formLayout.Controls.Add(inputPanel, 0, 0);
		formLayout.Controls.Add(previewPanel, 1, 0);
		Controls.Add(formLayout);

		_firstNameTextBox.Text = "Jan";
		_lastNameTextBox.Text = "Kowalski";
		_positionTextBox.Text = "Pielegniarz";
		_workplaceTextBox.Text = "Oddzial Ratunkowy";
	}

	private static Control CreateLabeledInput(string label, TextBox input)
	{
		var container = new Panel { Width = 285, Height = 66 };
		var textLabel = new Label { Text = label, AutoSize = true, Location = new Point(0, 6) };
		input.Location = new Point(0, 28);
		container.Controls.Add(textLabel);
		container.Controls.Add(input);
		return container;
	}

	private void GeneratePreview()
	{
		try
		{
			_currentBmpBytes = EmployeeCardGenerator.GenerateCardBmpBytes(
				_firstNameTextBox.Text.Trim(),
				_lastNameTextBox.Text.Trim(),
				_positionTextBox.Text.Trim(),
				_workplaceTextBox.Text.Trim(),
				_logoPath);

			using var stream = new MemoryStream(_currentBmpBytes);
			using var tempImage = Image.FromStream(stream);
			_previewPictureBox.Image?.Dispose();
			_previewPictureBox.Image = new Bitmap(tempImage);
		}
		catch (Exception ex)
		{
			MessageBox.Show(this, ex.Message, "Blad", MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
	}

	private void SaveBmp()
	{
		if (_currentBmpBytes is null)
		{
			MessageBox.Show(this, "Najpierw wygeneruj podglad.", "Informacja", MessageBoxButtons.OK, MessageBoxIcon.Information);
			return;
		}

		using var dialog = new SaveFileDialog
		{
			Filter = "Bitmap (*.bmp)|*.bmp",
			DefaultExt = "bmp",
			FileName = "employee-card.bmp"
		};

		if (dialog.ShowDialog(this) == DialogResult.OK)
		{
			File.WriteAllBytes(dialog.FileName, _currentBmpBytes);
			MessageBox.Show(this, "Plik zapisany.", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}
	}

	protected override void OnFormClosed(FormClosedEventArgs e)
	{
		_previewPictureBox.Image?.Dispose();
		base.OnFormClosed(e);
	}
}
