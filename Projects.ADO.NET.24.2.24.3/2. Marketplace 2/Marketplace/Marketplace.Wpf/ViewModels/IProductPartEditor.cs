namespace Marketplace.Wpf.ViewModels
{
    /// <summary>
    /// Контракт между формой товара (человек 3) и редакторами изображений/характеристик (человек 4).
    /// Форма вызывает: Load(id) при открытии, Validate() перед сохранением, Save(id) после сохранения товара.
    /// </summary>
    public interface IProductPartEditor
    {
        /// <summary>productId = 0 для нового товара.</summary>
        void Load(int productId);

        /// <summary>Список ошибок; пустой список = всё хорошо.</summary>
        IEnumerable<string> Validate();

        void Save(int productId);
    }
}
