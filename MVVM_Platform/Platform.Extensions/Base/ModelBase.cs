namespace Platform.Extensions
{
    public abstract class ModelBase :ObservableRecipient,IModel
    {
        private readonly ILogger? _logger;
        public ModelBase() { }

        public ModelBase(ILogger logger)
        {
            _logger = logger;
        }
        private string modelName = nameof(ModelBase);
        [JsonIgnore]
        public virtual string ModelName { get => modelName; set => modelName=value; }
        public void AddLog(EloggerLevel level, string message, string title = "")
        {
            if (string.IsNullOrEmpty(title))
            {
                title = $"{modelName}_{_logger?.GetFuncName()}";
            }
            _logger?.LogAny(level, message, title, EloggerMoudel.Model);
        }

    }
    public abstract class ModelBaseRecipient : ObservableRecipient, IModel
    {
        private readonly ILogger? _logger;
        public ModelBaseRecipient() { }

        public ModelBaseRecipient(ILogger logger)
        {
            _logger = logger;
        }

        private string modelName = nameof(ModelBase);
        [JsonIgnore]
        public virtual string ModelName { get => modelName; set => modelName = value; }

        public void AddLog(EloggerLevel level, string message, string title = "")
        {
            if (string.IsNullOrEmpty(title))
            {
                title = $"{modelName}_{_logger?.GetFuncName()}";
            }
            _logger?.LogAny(level, message, title, EloggerMoudel.Model);
        }
    }

}
