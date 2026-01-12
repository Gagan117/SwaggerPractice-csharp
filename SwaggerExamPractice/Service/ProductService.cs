using SwaggerExamPractice.Model;

namespace SwaggerExamPractice.Service
{
    public class ProductService
    {
        private readonly List<Product> products = new()
        {
            new Product { Id = 1, Name = "Android" },
            new Product { Id = 2, Name = "iPhone" }
        };

        public List<Product> GetAllProducts()
        {
            return products;
        }

        public Product? Get(int id) =>
            products.FirstOrDefault(p => p.Id == id);

        public void Add(Product product) =>
            products.Add(product);

        public bool Update(Product updated)
        {
            var p = products.FirstOrDefault(x => x.Id == updated.Id);
            if (p == null) return false;

            p.Name = updated.Name;
            return true;
        }

        public bool Delete(int id)
        {
            var p = products.FirstOrDefault(x => x.Id == id);
            if (p == null) return false;

            products.Remove(p);
            return true;
        }
    }
}
