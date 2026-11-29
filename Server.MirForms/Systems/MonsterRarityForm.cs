namespace Server;

internal sealed class MonsterRarityForm : Form
{
    private readonly CheckBox enabled = new() { AutoSize = true, Dock = DockStyle.Top };
    private readonly DataGridView grid = new()
    {
        Dock = DockStyle.Fill, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
        RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };
    private readonly List<(string Section, string Key, DataGridViewCell Cell, bool Integer)> fields = new();

    public MonsterRarityForm()
    {
        Text = GameLanguage.Get("Monster Rarity");
        ClientSize = new Size(660, 340);
        MinimumSize = new Size(540, 340);
        StartPosition = FormStartPosition.CenterParent;
        Padding = new Padding(10);
        enabled.Text = GameLanguage.Get("Enable monster rarity");
        enabled.Checked = Settings.MonsterRarityEnabled;
        grid.Columns.Add("Setting", GameLanguage.Get("Setting"));
        grid.Columns[0].ReadOnly = true;
        grid.Columns[0].FillWeight = 190;
        grid.Columns.Add("Uncommon", GameLanguage.Get("Uncommon"));
        grid.Columns.Add("Rare", GameLanguage.Get("Rare"));
        grid.Columns.Add("Elite", GameLanguage.Get("Elite"));
        foreach (DataGridViewColumn column in grid.Columns) column.SortMode = DataGridViewColumnSortMode.NotSortable;
        AddRow("ChancePercent", GameLanguage.Get("Spawn chance (%)"), Settings.MonsterRarityUncommonChancePercent, Settings.MonsterRarityRareChancePercent, Settings.MonsterRarityEliteChancePercent);
        AddRow("HpMultiplier", GameLanguage.Get("HP multiplier"), Settings.MonsterRarityUncommonHpMultiplier, Settings.MonsterRarityRareHpMultiplier, Settings.MonsterRarityEliteHpMultiplier);
        AddRow("DefenseMultiplier", GameLanguage.Get("Defense multiplier"), Settings.MonsterRarityUncommonDefenseMultiplier, Settings.MonsterRarityRareDefenseMultiplier, Settings.MonsterRarityEliteDefenseMultiplier);
        AddRow("DamageMultiplier", GameLanguage.Get("Damage multiplier"), Settings.MonsterRarityUncommonDamageMultiplier, Settings.MonsterRarityRareDamageMultiplier, Settings.MonsterRarityEliteDamageMultiplier);
        AddRow("ExpMultiplier", GameLanguage.Get("Experience multiplier"), Settings.MonsterRarityUncommonExpMultiplier, Settings.MonsterRarityRareExpMultiplier, Settings.MonsterRarityEliteExpMultiplier);
        AddRow("GoldMultiplier", GameLanguage.Get("Gold amount multiplier"), Settings.MonsterRarityUncommonGoldMultiplier, Settings.MonsterRarityRareGoldMultiplier, Settings.MonsterRarityEliteGoldMultiplier);
        AddRow("ItemDropBonusPercent", GameLanguage.Get("Item drop bonus (%)"), Settings.MonsterRarityUncommonItemDropBonusPercent, Settings.MonsterRarityRareItemDropBonusPercent, Settings.MonsterRarityEliteItemDropBonusPercent);
        AddRow("GoldDropBonusPercent", GameLanguage.Get("Gold drop bonus (%)"), Settings.MonsterRarityUncommonGoldDropBonusPercent, Settings.MonsterRarityRareGoldDropBonusPercent, Settings.MonsterRarityEliteGoldDropBonusPercent);
        var save = new Button { Text = GameLanguage.Get("Save"), AutoSize = true };
        var cancel = new Button { Text = GameLanguage.Get("Cancel"), AutoSize = true, DialogResult = DialogResult.Cancel };
        save.Click += (_, _) => SaveChanges();
        CancelButton = cancel;
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, FlowDirection = FlowDirection.RightToLeft };
        buttons.Controls.AddRange([cancel, save]);
        Controls.AddRange([grid, enabled, buttons]);
    }

    private void AddRow<T>(string key, string label, T uncommon, T rare, T elite)
    {
        var row = grid.Rows[grid.Rows.Add(label, uncommon, rare, elite)];
        for (int i = 1; i < row.Cells.Count; i++)
        {
            string tier = grid.Columns[i].Name;
            bool chance = key == "ChancePercent";
            fields.Add((chance ? "General" : tier, chance ? tier + key : key, row.Cells[i], typeof(T) == typeof(int)));
        }
    }

    private void SaveChanges()
    {
        if (!grid.EndEdit()) return;
        var values = new Dictionary<(string, string), string> { [("General", "Enabled")] = enabled.Checked.ToString() };
        foreach (var field in fields)
        {
            string text = Convert.ToString(field.Cell.Value)?.Trim();
            bool valid = field.Integer ? int.TryParse(text, out _) : double.TryParse(text, out double value) && double.IsFinite(value) && value >= 0 && (field.Section != "General" || value <= 100);
            if (!valid)
            {
                grid.CurrentCell = field.Cell;
                MessageBox.Show(this, GameLanguage.Get("Enter a valid number. Spawn chances must be between 0 and 100, multipliers nonnegative, and drop bonuses whole numbers."), Text);
                return;
            }
            values.Add((field.Section, field.Key), text);
        }
        try
        {
            Settings.SaveMonsterRarity(values);
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
