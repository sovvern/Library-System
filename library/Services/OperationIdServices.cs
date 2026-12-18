namespace library.Services;

public class OperationIdService: ITransientOp, ISingletonOp, IScopedOp
{
    public Guid OperationId {get; }
    public OperationIdService()
    {
        OperationId = Guid.NewGuid();
    } 
}