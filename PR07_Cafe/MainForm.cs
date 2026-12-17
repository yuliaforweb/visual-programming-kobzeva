namespace Lab07_Cafe;

// одна позиція меню
class Dish
{
    public string Name = "";
    public decimal Price;
    public string Kind = "";
    public CheckBox Check = new CheckBox();
    public NumericUpDown Qty = new NumericUpDown();
    public PictureBox Pic = new PictureBox();
}

public class MainForm : Form
{
    List<Dish> dishes = new List<Dish>();
    Dish spaghetti = new Dish();

    // вибір для складної страви
    GroupBox grpSauce = new GroupBox();
    GroupBox grpExtra = new GroupBox();
    RadioButton[] sauces = new RadioButton[3];
    decimal[] saucePrice = { 10, 25, 20 };
    Color[] sauceColor = { Color.Red, Color.Firebrick, Color.Ivory };
    CheckBox[] extras = new CheckBox[3];
    decimal[] extraPrice = { 50, 60, 20 };

    CheckBox chkCard = new CheckBox();
    TextBox tbReceipt = new TextBox();
    Label lblTotal = new Label();
    FlowLayoutPanel pnlPics = new FlowLayoutPanel();
    bool loading = true;

    public MainForm()
    {
        Text = "Кафе";
        ClientSize = new Size(820, 580);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Font = new Font("Segoe UI", 10f);

        var title = new Label { Text = "Меню", Font = new Font("Segoe UI", 18f, FontStyle.Bold), ForeColor = Color.Firebrick, AutoSize = true, Left = 15, Top = 8 };
        Controls.Add(title);

        int y = 55;
        AddSection("Напої", ref y);
        AddDish("Кава", 40, "coffee", ref y);
        AddDish("Чай", 25, "tea", ref y);
        AddDish("Сік", 35, "juice", ref y);
        y += 8;
        AddSection("Перші страви", ref y);
        AddDish("Борщ", 70, "borsch", ref y);
        AddDish("Суп", 60, "soup", ref y);
        y += 8;
        AddSection("Складна страва", ref y);
        spaghetti = AddDish("Спагеті (від 90 грн)", 90, "spaghetti", ref y);
        BuildSpaghettiOptions(ref y);

        chkCard.Text = "Картка постійного клієнта (знижка 10%)";
        chkCard.AutoSize = true;
        chkCard.Location = new Point(15, 500);
        chkCard.CheckedChanged += (s, e) => Recalc();
        Controls.Add(chkCard);

        var btnClear = new Button { Text = "Скасувати все" };
        btnClear.SetBounds(15, 525, 140, 28);
        btnClear.Click += (s, e) => ClearAll();
        Controls.Add(btnClear);

        // права частина: картинки, чек, сума
        pnlPics.SetBounds(500, 15, 305, 215);
        pnlPics.AutoScroll = true;
        Controls.Add(pnlPics);

        tbReceipt.Multiline = true;
        tbReceipt.ReadOnly = true;
        tbReceipt.ScrollBars = ScrollBars.Vertical;
        tbReceipt.Font = new Font("Consolas", 9.5f);
        tbReceipt.SetBounds(500, 240, 305, 235);
        Controls.Add(tbReceipt);

        lblTotal.Font = new Font("Segoe UI", 13f, FontStyle.Bold);
        lblTotal.SetBounds(500, 485, 305, 60);
        Controls.Add(lblTotal);

        loading = false;
        Recalc();
    }

    void AddSection(string text, ref int y)
    {
        Controls.Add(new Label { Text = text, Font = new Font("Segoe UI", 10f, FontStyle.Bold), AutoSize = true, Left = 15, Top = y });
        y += 26;
    }

    Dish AddDish(string name, decimal price, string kind, ref int y)
    {
        var d = new Dish { Name = name, Price = price, Kind = kind };

        d.Check.Text = name + (kind == "spaghetti" ? "" : ", " + price + " грн");
        d.Check.AutoSize = true;
        d.Check.Location = new Point(25, y);
        d.Check.CheckedChanged += (s, e) => DishChanged(d);
        Controls.Add(d.Check);

        d.Qty.Minimum = 1;
        d.Qty.Maximum = 10;
        d.Qty.Value = 1;
        d.Qty.Enabled = false;
        d.Qty.SetBounds(390, y - 3, 55, 27);
        d.Qty.ValueChanged += (s, e) => Recalc();
        Controls.Add(d.Qty);
        Controls.Add(new Label { Text = "шт.", AutoSize = true, Left = 448, Top = y });

        d.Pic.Size = new Size(100, 100);
        d.Pic.SizeMode = PictureBoxSizeMode.StretchImage;
        d.Pic.Image = Pictures.Make(kind, kind == "spaghetti" ? sauceColor[0] : null);
        d.Pic.Visible = false;
        d.Pic.Margin = new Padding(3);

        dishes.Add(d);
        y += 28;
        return d;
    }

    void BuildSpaghettiOptions(ref int y)
    {
        grpSauce.Text = "Соус";
        grpSauce.SetBounds(40, y, 210, 100);
        string[] sn = { "Кетчуп (+10)", "Болоньєзе (+25)", "Вершковий (+20)" };
        for (int i = 0; i < 3; i++)
        {
            sauces[i] = new RadioButton { Text = sn[i], AutoSize = true, Location = new Point(10, 22 + i * 25) };
            int k = i;
            sauces[i].CheckedChanged += (s, e) =>
            {
                if (sauces[k].Checked)
                {
                    spaghetti.Pic.Image = Pictures.Make("spaghetti", sauceColor[k]);
                    Recalc();
                }
            };
            grpSauce.Controls.Add(sauces[i]);
        }
        sauces[0].Checked = true;
        Controls.Add(grpSauce);

        grpExtra.Text = "Додатки";
        grpExtra.SetBounds(260, y, 185, 100);
        string[] en = { "М'ясо (+50)", "Риба (+60)", "Сир (+20)" };
        for (int i = 0; i < 3; i++)
        {
            extras[i] = new CheckBox { Text = en[i], AutoSize = true, Location = new Point(10, 22 + i * 25) };
            extras[i].CheckedChanged += (s, e) => Recalc();
            grpExtra.Controls.Add(extras[i]);
        }
        Controls.Add(grpExtra);

        // поки страву не вибрано, складники неактивні
        grpSauce.Enabled = false;
        grpExtra.Enabled = false;
        y += 105;
    }

    void DishChanged(Dish d)
    {
        d.Qty.Enabled = d.Check.Checked;
        d.Pic.Visible = d.Check.Checked;
        if (d.Check.Checked)
        {
            if (!pnlPics.Controls.Contains(d.Pic))
                pnlPics.Controls.Add(d.Pic);
        }
        else
        {
            // відмовились від страви
            d.Qty.Value = 1;
            pnlPics.Controls.Remove(d.Pic);
        }

        if (d == spaghetti)
        {
            grpSauce.Enabled = d.Check.Checked;
            grpExtra.Enabled = d.Check.Checked;
            if (!d.Check.Checked)
            {
                sauces[0].Checked = true;
                foreach (var c in extras) c.Checked = false;
            }
        }
        Recalc();
    }

    decimal SpaghettiPrice()
    {
        decimal p = spaghetti.Price;
        for (int i = 0; i < 3; i++)
        {
            if (sauces[i].Checked) p += saucePrice[i];
            if (extras[i].Checked) p += extraPrice[i];
        }
        return p;
    }

    void Recalc()
    {
        if (loading) return;

        decimal sum = 0;
        var sb = new System.Text.StringBuilder();
        foreach (var d in dishes)
        {
            if (!d.Check.Checked) continue;
            decimal price = d == spaghetti ? SpaghettiPrice() : d.Price;
            decimal line = price * d.Qty.Value;
            sum += line;

            string name = d == spaghetti ? "Спагеті" : d.Name;
            sb.AppendLine(name + " x" + d.Qty.Value + "  " + line + " грн");
            if (d == spaghetti)
            {
                for (int i = 0; i < 3; i++)
                {
                    if (sauces[i].Checked) sb.AppendLine("   соус: " + sauces[i].Text.Split(' ')[0]);
                    if (extras[i].Checked) sb.AppendLine("   + " + extras[i].Text.Split(' ')[0].ToLower());
                }
            }
        }

        // знижка: 10% по картці, ще 5% якщо замовлення від 500 грн
        int percent = 0;
        if (chkCard.Checked) percent += 10;
        if (sum >= 500) percent += 5;
        decimal discount = sum * percent / 100;

        if (sum == 0)
            sb.AppendLine("Нічого не вибрано");
        else
        {
            sb.AppendLine();
            sb.AppendLine("Сума: " + sum + " грн");
            if (percent > 0)
                sb.AppendLine("Знижка " + percent + "%: -" + discount + " грн");
        }
        tbReceipt.Text = sb.ToString();
        lblTotal.Text = "До сплати: " + (sum - discount).ToString("0.##") + " грн";
    }

    void ClearAll()
    {
        foreach (var d in dishes)
            d.Check.Checked = false;
        chkCard.Checked = false;
    }
}
