using System;
using ReportingSystem.Patterns;

/// <summary>
/// Factory class for creating document types.
/// </summary>
public class DocumentFactory
{
    /// <summary>
    /// Creates a document based on the specified type.
    /// </summary>
    /// <param name="type">The type of document to create.</param>
    /// <returns>An instance of IReport.</returns>
    public static IReport CreateDocument(string type)
    {
        if (type == "PDF")
        {
            return new PDFDocument();
        }
        else if (type == "Word")
        {
            return new WordDocument();
        }
        throw new ArgumentException("Invalid document type");
    }
}
