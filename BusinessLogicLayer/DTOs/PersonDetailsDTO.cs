namespace BusinessLogicLayer.DTOs
{
    public class PersonDetailsDTO<T>
    {
        public T Person { get; set; }
        public List<ItemDTO> Works { get; set; }
    }
}
