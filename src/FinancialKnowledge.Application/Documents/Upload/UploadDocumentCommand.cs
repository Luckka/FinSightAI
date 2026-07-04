namespace FinancialKnowledge.Application.Documents.Upload;

public sealed record UploadDocumentCommand(
    string FileName,
    string ContentType,
    long SizeInBytes,
    Stream Content,
    string CorrelationId);
