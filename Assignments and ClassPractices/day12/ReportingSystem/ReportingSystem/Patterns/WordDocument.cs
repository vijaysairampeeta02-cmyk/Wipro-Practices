/// <summary>
/// Class representing a Word document.
/// </summary>
public class WordDocument : IReport
{
    /// <summary>
    /// Gets the content of the Word document.
    /// </summary>
    /// <returns>The content of the Word document.</returns>
    public string GetContent()
    {
        return "Word Document Content";
    }
}
