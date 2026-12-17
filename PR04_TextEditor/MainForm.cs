using System.Drawing.Printing;
using System.Text;

namespace Lab04_TextEditor;

public class MainForm : Form
{
    RichTextBox richTextBox1 = new RichTextBox();
    OpenFileDialog openFileDialog1 = new OpenFileDialog();
    SaveFileDialog saveFileDialog1 = new SaveFileDialog();
    FontDialog fontDialog1 = new FontDialog();
    PrintDialog printDialog1 = new PrintDialog();
    PrintDocument printDocument1 = new PrintDocument();
    string printText = "";
    int printPos = 0;

    public MainForm()
    {
        Text = "Текстовий редактор";
        ClientSize = new Size(760, 520);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9.5f);

        // поле для тексту
        richTextBox1.Dock = DockStyle.Fill;
        richTextBox1.Font = new Font("Consolas", 11f);
        richTextBox1.ContextMenuStrip = MakeContextMenu();

        var menu = MakeMenu();
        var tools = MakeToolStrip();

        // порядок додавання важливий: Fill має бути першим, інакше він залізе під меню
        Controls.Add(richTextBox1);
        Controls.Add(tools);
        Controls.Add(menu);
        MainMenuStrip = menu;

        printDialog1.Document = printDocument1;
        printDocument1.PrintPage += PrintPage;
    }

    MenuStrip MakeMenu()
    {
        var ms = new MenuStrip();

        var file = new ToolStripMenuItem("Файл");
        file.DropDownItems.Add("Відкрити", null, (s, e) => OpenFile());
        file.DropDownItems.Add("Зберегти", null, (s, e) => SaveFile());
        file.DropDownItems.Add("Друк", null, (s, e) => PrintText());
        file.DropDownItems.Add(new ToolStripSeparator());
        file.DropDownItems.Add("Вихід", null, (s, e) => Close());

        var edit = new ToolStripMenuItem("Правка");
        edit.DropDownItems.Add("Копіювати", null, (s, e) => richTextBox1.Copy());
        edit.DropDownItems.Add("Вирізати", null, (s, e) => richTextBox1.Cut());
        edit.DropDownItems.Add("Вставити", null, (s, e) => richTextBox1.Paste());

        var format = new ToolStripMenuItem("Формат");
        format.DropDownItems.Add("Шрифт...", null, (s, e) => ChooseFont());

        var help = new ToolStripMenuItem("Довідка");
        help.DropDownItems.Add("Про програму", null, (s, e) => ShowAbout());

        ms.Items.AddRange(new ToolStripItem[] { file, edit, format, help });
        return ms;
    }

    ContextMenuStrip MakeContextMenu()
    {
        var cm = new ContextMenuStrip();
        cm.Items.Add("Копіювати", null, (s, e) => richTextBox1.Copy());
        cm.Items.Add("Вирізати", null, (s, e) => richTextBox1.Cut());
        cm.Items.Add("Вставити", null, (s, e) => richTextBox1.Paste());
        cm.Items.Add("Шрифт", null, (s, e) => ChooseFont());
        return cm;
    }

    ToolStrip MakeToolStrip()
    {
        var ts = new ToolStrip();
        ts.Items.Add(Btn("Відкрити", (s, e) => OpenFile()));
        ts.Items.Add(Btn("Зберегти", (s, e) => SaveFile()));
        ts.Items.Add(Btn("Друк", (s, e) => PrintText()));
        ts.Items.Add(new ToolStripSeparator());
        ts.Items.Add(Btn("Копіювати", (s, e) => richTextBox1.Copy()));
        ts.Items.Add(Btn("Вирізати", (s, e) => richTextBox1.Cut()));
        ts.Items.Add(Btn("Вставити", (s, e) => richTextBox1.Paste()));
        ts.Items.Add(new ToolStripSeparator());
        ts.Items.Add(Btn("Шрифт", (s, e) => ChooseFont()));
        return ts;
    }

    ToolStripButton Btn(string text, EventHandler click)
    {
        var b = new ToolStripButton(text);
        b.DisplayStyle = ToolStripItemDisplayStyle.Text;
        b.Click += click;
        return b;
    }

    void OpenFile()
    {
        openFileDialog1.Filter = "txt files (*.txt)|*.txt|rtf files (*.rtf)|*.rtf|All files (*.*)|*.*";
        if (openFileDialog1.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            if (Path.GetExtension(openFileDialog1.FileName).ToLower() == ".rtf")
            {
                richTextBox1.LoadFile(openFileDialog1.FileName, RichTextBoxStreamType.RichText);
            }
            else
            {
                var read = new StreamReader(openFileDialog1.FileName, Encoding.GetEncoding("utf-8"));
                richTextBox1.Text = read.ReadToEnd();
                read.Close();
            }
            richTextBox1.Modified = false;
            Text = "Текстовий редактор - " + openFileDialog1.FileName;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не вдалося відкрити файл:\n" + ex.Message);
        }
    }

    // збереження тексту в utf-8
    void save()
    {
        var write = new StreamWriter(saveFileDialog1.FileName, false, Encoding.GetEncoding("utf-8"));
        write.Write(richTextBox1.Text);
        write.Close();
        richTextBox1.Modified = false;
    }

    void SaveFile()
    {
        saveFileDialog1.FileName = openFileDialog1.FileName;
        saveFileDialog1.Filter = "txt files (*.txt)|*.txt|rtf files (*.rtf)|*.rtf|All files (*.*)|*.*";
        saveFileDialog1.OverwritePrompt = true;
        if (saveFileDialog1.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            // для rtf зберігаємо з форматуванням, інакше звичайний текст через save()
            if (Path.GetExtension(saveFileDialog1.FileName).ToLower() == ".rtf")
            {
                richTextBox1.SaveFile(saveFileDialog1.FileName, RichTextBoxStreamType.RichText);
                richTextBox1.Modified = false;
            }
            else
            {
                save();
            }
            Text = "Текстовий редактор - " + saveFileDialog1.FileName;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не вдалося зберегти файл:\n" + ex.Message);
        }
    }

    void ChooseFont()
    {
        fontDialog1.Font = richTextBox1.SelectionFont ?? richTextBox1.Font;
        if (fontDialog1.ShowDialog() == DialogResult.OK)
        {
            // якщо нічого не виділено, шрифт змінюється для нового тексту
            richTextBox1.SelectionFont = fontDialog1.Font;
        }
    }

    void PrintText()
    {
        if (printDialog1.ShowDialog() == DialogResult.OK)
        {
            printText = richTextBox1.Text;
            printPos = 0;
            printDocument1.Print();
        }
    }

    void PrintPage(object sender, PrintPageEventArgs e)
    {
        var g = e.Graphics!;
        var font = richTextBox1.Font;
        var area = new RectangleF(e.MarginBounds.Left, e.MarginBounds.Top, e.MarginBounds.Width, e.MarginBounds.Height);
        string rest = printText.Substring(printPos);

        g.MeasureString(rest, font, area.Size, StringFormat.GenericTypographic, out int chars, out int lines);
        g.DrawString(rest, font, Brushes.Black, area, StringFormat.GenericTypographic);

        printPos += chars;
        e.HasMorePages = printPos < printText.Length;
    }

    void ShowAbout()
    {
        MessageBox.Show("Текстовий редактор\nПрактична робота №4\n\nРозробник: Кобзева Юлія\nГрупа: аІк43",
            "Довідка", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
