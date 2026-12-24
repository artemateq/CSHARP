interface IOutput
{
    void Show();
    void Show(string info);
}

partial class MyArray : IOutput
{
    private int[] arr;

    public MyArray(int[] arr)
    {
        this.arr = arr;
    }

    public void Show()
    {
        Console.WriteLine(string.Join(" ", arr));
    }

    public void Show(string info)
    {
        Console.WriteLine(info);
        Show();
    }
}
