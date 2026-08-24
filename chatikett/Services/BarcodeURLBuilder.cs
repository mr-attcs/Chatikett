public static class BarcodeURLBuilder
{
    public static string Build(string barcodeValue)
    {
        var encodedData = Uri.EscapeDataString(barcodeValue);
        return "https://barcode.tec-it.com/barcode.ashx" +
                $"?code=Code128&data={encodedData}&dpi=96&modulewidth=2&unit=px&translate-esc=on";
    }
}