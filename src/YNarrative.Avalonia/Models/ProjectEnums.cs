namespace YNarrative.Avalonia.Models;

public enum Locale // TODO: 放进 LocaleEnum.cs
{
    ZhCn,
    ZhTw,
    EnUs,
    JaJp,
    KoKr
}

public enum OutputFormat // TODO: 放进 ProjectInfo
{
    Json,
    Sqlite,
    Binary
}

public enum RuntimeLayout // TODO: 放进 ProjectInfo
{
    Adjacency,
    Csr
}

public enum BinaryLayout // TODO: 放进 ProjectInfo
{
    EdgeSet,
    Csr
}