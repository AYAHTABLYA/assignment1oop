namespace assignment1app.@enum
{
    [Flags]
    public enum  Permission : byte
{
        None = 0,
        Read = 1,   
        Write = 2,   
        Delete = 4,   
        Execute = 8
    }
    
}
