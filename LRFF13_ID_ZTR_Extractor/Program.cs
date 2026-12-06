namespace LRFF13_ID_ZTR_Extractor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            if (args.Length != 3 && args.Length != 4)
            {
                Console.WriteLine("Usage:");
                Console.WriteLine(@"Parameter 1: Path to item.json (exported from weiss_data\db\resident\item.wdb");
                Console.WriteLine(@"Parameter 2: Path to txtres_us.txt (exported from weiss_data\txtres\resident\system\txtres_us.ztr");
                Console.WriteLine(@"Parameter 3: Output folder path");
                Console.WriteLine(@"Parameter 4: Export type switch, available options: csv, md, or both (optional, default is both)");
                Console.WriteLine("Example: " + "LRFF13_ID_ZTR_Extractor.exe " +
                                    "\"C:\\Program Files (x86)\\Steam\\steamapps\\common\\LIGHTNING RETURNS FINAL FANTASY XIII\\weiss_data\\db\\resident\\item.json\" " +
                                    "\"C:\\Program Files (x86)\\Steam\\steamapps\\common\\LIGHTNING RETURNS FINAL FANTASY XIII\\weiss_data\\txtres\\resident\\system\\txtres_us.txt\" " +
                                    "\"c:\\temp\\IdOutput\" " +
                                    "md");
                return;
            }

            if(!File.Exists(args[0]))
            {
                Console.WriteLine($"Item file does not exist: {args[0]}");
                return;
            }

            if (!File.Exists(args[1]))
            {
                Console.WriteLine($"Txtres file does not exist: {args[1]}");
                return;
            }

            string outputFolder = args[2];
            if(!Directory.Exists(outputFolder))
            {
                Console.WriteLine($"Output folder does not exist: {outputFolder}");
                return;
            }

            string outputType = "both";
            if(args.Length == 4)
            {
                if (args[3] == "csv" || args[3] == "md")
                    outputType = args[3];
                else
                    Console.WriteLine($"Warning: Invalid output type: {args[3]}, defaulting to both.");
            }

            if (!outputFolder.EndsWith("\\"))
                outputFolder += "\\";

            var parser = new ItemWdbParser(args[0], args[1]);
            if (outputType == "csv" || outputType == "both")
                ExportToCsv(parser, outputFolder);

            if (outputType == "md" || outputType == "both")
                ExportToMarkdown(parser, outputFolder);

        }

        static private void ExportToCsv(ItemWdbParser parser, string outputFolder)
        {
            var csvParser = new CsvParser(parser);
            csvParser.Parse("cos", $"{outputFolder}item_costumes.csv");
            csvParser.Parse("wea", $"{outputFolder}item_weapons.csv");
            csvParser.Parse("shi", $"{outputFolder}item_shields.csv");
            csvParser.Parse("acc", $"{outputFolder}item_accesories.csv");
            csvParser.Parse("it", $"{outputFolder}item_potions.csv");
            csvParser.Parse("mg", $"{outputFolder}item_debuffs.csv");
            csvParser.Parse("abi", $"{outputFolder}item_garb_abilities.csv");
            csvParser.Parse("at", $"{outputFolder}item_attacks.csv");
            csvParser.Parse("e", $"{outputFolder}item_cosmetics.csv");
            csvParser.Parse("gd", $"{outputFolder}item_guarding.csv");
            csvParser.Parse("gil", $"{outputFolder}item_gil.csv");
            csvParser.Parse("key", $"{outputFolder}item_key_items.csv");
            csvParser.Parse("libra", $"{outputFolder}item_libra.csv");
            csvParser.Parse("mat", $"{outputFolder}item_materials.csv");
            csvParser.Parse("mb", $"{outputFolder}item_magics.csv");
            csvParser.Parse("ac", $"{outputFolder}item_atb.csv");
            csvParser.Parse("av", $"{outputFolder}item_evade.csv");
            csvParser.Parse("ga", $"{outputFolder}item_counters.csv");
            csvParser.Parse("ma", $"{outputFolder}item_ruin.csv");
            csvParser.Parse("mc", $"{outputFolder}item_elemental.csv");
            csvParser.Parse("ms", $"{outputFolder}item_ultimates.csv");
        }

        static private void ExportToMarkdown(ItemWdbParser parser, string outputFolder)
        {
            var markdownParser = new MarkdownParser(parser);
            markdownParser.Parse("cos", $"{outputFolder}item_costumes.md");
            markdownParser.Parse("wea", $"{outputFolder}item_weapons.md");
            markdownParser.Parse("shi", $"{outputFolder}item_shields.md");
            markdownParser.Parse("acc", $"{outputFolder}item_accesories.md");
            markdownParser.Parse("it", $"{outputFolder}item_potions.md");
            markdownParser.Parse("mg", $"{outputFolder}item_debuffs.md");
            markdownParser.Parse("abi", $"{outputFolder}item_garb_abilities.md");
            markdownParser.Parse("at", $"{outputFolder}item_attacks.md");
            markdownParser.Parse("e", $"{outputFolder}item_cosmetics.md");
            markdownParser.Parse("gd", $"{outputFolder}item_guarding.md");
            markdownParser.Parse("gil", $"{outputFolder}item_gil.md");
            markdownParser.Parse("key", $"{outputFolder}item_key_items.md");
            markdownParser.Parse("libra", $"{outputFolder}item_libra.md");
            markdownParser.Parse("mat", $"{outputFolder}item_materials.md");
            markdownParser.Parse("mb", $"{outputFolder}item_magics.md");
            markdownParser.Parse("ac", $"{outputFolder}item_atb.md");
            markdownParser.Parse("av", $"{outputFolder}item_evade.md");
            markdownParser.Parse("ga", $"{outputFolder}item_counters.md");
            markdownParser.Parse("ma", $"{outputFolder}item_ruin.md");
            markdownParser.Parse("mc", $"{outputFolder}item_elemental.md");
            markdownParser.Parse("ms", $"{outputFolder}item_ultimates.md");
        }
    }
}
