namespace YNarrative.Avalonia.Models;

public enum Locale
{
    ZhCn,
    ZhTw,
    EnUs,
    JaJp,
    KoKr
}

public enum OutputFormat
{
    Json,
    Sqlite,
    Binary
}

public enum RuntimeLayout
{
    Adjacency,
    Csr
}

public enum BinaryLayout
{
    EdgeSet,
    Csr
}

public enum Status
{
    Draft,
    Review,
    Pending,
    Done
}