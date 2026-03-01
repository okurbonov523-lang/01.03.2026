using System;
using System.Collections.Generic;

public static class PostService
{
    private static List<Post> posts = new List<Post>();
    private static int nextId = 1;

    public static void CreatePost(string title, string description, int categoryId)
    {
        Post newPost = new Post();
        newPost.Id = nextId;
        nextId++;
        newPost.Title = title;
        newPost.Description = description;
        newPost.CategoryId = categoryId;
        newPost.CreatedAt = DateTime.Now;
        
        posts.Add(newPost);
        Console.WriteLine("Post created successfully");
    }

    public static List<Post> GetPosts()
    {
        return posts;
    }

    public static Post GetPostById(int id)
    {
        for (int i = 0; i < posts.Count; i++)
        {
            if (posts[i].Id == id)
            {
                return posts[i];
            }
        }
        return null;
    }

    public static Post GetPostByName(string name)
    {
        for (int i = 0; i < posts.Count; i++)
        {
            if (posts[i].Title == name)
            {
                return posts[i];
            }
        }
        return null;
    }

    public static List<Post> GetPostsByDate(DateTime date)
    {
        List<Post> result = new List<Post>();
        for (int i = 0; i < posts.Count; i++)
        {
            if (posts[i].CreatedAt.Date == date.Date)
            {
                result.Add(posts[i]);
            }
        }
        return result;
    }

    public static List<Post> GetPostsByCategoryId(int id)
    {
        List<Post> result = new List<Post>();
        for (int i = 0; i < posts.Count; i++)
        {
            if (posts[i].CategoryId == id)
            {
                result.Add(posts[i]);
            }
        }
        return result;
    }

    public static void DeletePost(int id)
    {
        for (int i = 0; i < posts.Count; i++)
        {
            if (posts[i].Id == id)
            {
                posts.RemoveAt(i);
                Console.WriteLine("Post deleted successfully");
                return;
            }
        }
        Console.WriteLine("Post not found");
    }
}

public static class CategoryService
{
    private static List<Category> categories = new List<Category>();
    private static int nextId = 1;

    public static void CreateCategory(string name)
    {
        Category newCategory = new Category();
        newCategory.Id = nextId;
        nextId++;
        newCategory.Name = name;
        newCategory.CreatedAt = DateTime.Now;
        
        categories.Add(newCategory);
        Console.WriteLine("Category created successfully");
    }

    public static List<Category> GetCategories()
    {
        return categories;
    }

    public static Category GetCategoryById(int id)
    {
        for (int i = 0; i < categories.Count; i++)
        {
            if (categories[i].Id == id)
            {
                return categories[i];
            }
        }
        return null;
    }

    public static Category GetCategoryByName(string name)
    {
        for (int i = 0; i < categories.Count; i++)
        {
            if (categories[i].Name == name)
            {
                return categories[i];
            }
        }
        return null;
    }

    public static List<Category> GetCategoryByDate(DateTime date)
    {
        List<Category> result = new List<Category>();
        for (int i = 0; i < categories.Count; i++)
        {
            if (categories[i].CreatedAt.Date == date.Date)
            {
                result.Add(categories[i]);
            }
        }
        return result;
    }

    public static void DeleteCategory(int id)
    {
        for (int i = 0; i < categories.Count; i++)
        {
            if (categories[i].Id == id)
            {
                categories.RemoveAt(i);
                Console.WriteLine("Category deleted successfully");
                return;
            }
        }
        Console.WriteLine("Category not found");
    }
}

public class Post
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public int CategoryId { get; set; }
}

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; }
    public DateTime CreatedAt { get; set; }
}

class Program
{
    static void Main()
    {
        // Test CategoryService
        Console.WriteLine("=== Testing CategoryService ===");
        CategoryService.CreateCategory("Technology");
        CategoryService.CreateCategory("Programming");
        CategoryService.CreateCategory("Design");
        
        List<Category> allCategories = CategoryService.GetCategories();
        Console.WriteLine("\nAll Categories:");
        for (int i = 0; i < allCategories.Count; i++)
        {
            Console.WriteLine(allCategories[i].Id + ": " + allCategories[i].Name);
        }
        
        Category catById = CategoryService.GetCategoryById(2);
        if (catById != null)
        {
            Console.WriteLine("\nCategory with ID 2: " + catById.Name);
        }
        
        // Test PostService
        Console.WriteLine("\n=== Testing PostService ===");
        PostService.CreatePost("C# Tutorial", "Learn C# programming", 2);
        PostService.CreatePost("ASP.NET Core", "Build web applications", 2);
        PostService.CreatePost("UI Design", "User interface principles", 3);
        
        List<Post> allPosts = PostService.GetPosts();
        Console.WriteLine("\nAll Posts:");
        for (int i = 0; i < allPosts.Count; i++)
        {
            Console.WriteLine(allPosts[i].Id + ": " + allPosts[i].Title + " (Category: " + allPosts[i].CategoryId + ")");
        }
        
        Post postById = PostService.GetPostById(1);
        if (postById != null)
        {
            Console.WriteLine("\nPost with ID 1: " + postById.Title);
            Console.WriteLine("Description: " + postById.Description);
        }
        
        Post postByName = PostService.GetPostByName("ASP.NET Core");
        if (postByName != null)
        {
            Console.WriteLine("\nPost with name 'ASP.NET Core': " + postByName.Description);
        }
        
        List<Post> postsByCategory = PostService.GetPostsByCategoryId(2);
        Console.WriteLine("\nPosts in Category 2 (Programming):");
        for (int i = 0; i < postsByCategory.Count; i++)
        {
            Console.WriteLine("- " + postsByCategory[i].Title);
        }
        
        PostService.DeletePost(1);
        
        Console.WriteLine("\nAll Posts after deletion:");
        allPosts = PostService.GetPosts();
        for (int i = 0; i < allPosts.Count; i++)
        {
            Console.WriteLine(allPosts[i].Id + ": " + allPosts[i].Title);
        }
    }
}

// ===================Generics=================


public interface IRepository<T>
{
    void Add(T item);
    List<T> GetAll();
    T GetById(int id);
    T GetByName(string name);
    List<T> GetByDate(DateTime date);
    void Delete(int id);
}

public class PostRepository : IRepository<Post>
{
    private List<Post> items = new List<Post>();
    private int nextId = 1;

    public void Add(Post item)
    {
        item.Id = nextId;
        nextId++;
        items.Add(item);
    }

    public List<Post> GetAll()
    {
        return items;
    }

    public Post GetById(int id)
    {
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i].Id == id)
            {
                return items[i];
            }
        }
        return null;
    }

    public Post GetByName(string name)
    {
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i].Title == name)
            {
                return items[i];
            }
        }
        return null;
    }

    public List<Post> GetByDate(DateTime date)
    {
        List<Post> result = new List<Post>();
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i].CreatedAt.Date == date.Date)
            {
                result.Add(items[i]);
            }
        }
        return result;
    }

    public void Delete(int id)
    {
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i].Id == id)
            {
                items.RemoveAt(i);
                return;
            }
        }
    }
}

public class CategoryRepository : IRepository<Category>
{
    private List<Category> items = new List<Category>();
    private int nextId = 1;

    public void Add(Category item)
    {
        item.Id = nextId;
        nextId++;
        items.Add(item);
    }

    public List<Category> GetAll()
    {
        return items;
    }

    public Category GetById(int id)
    {
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i].Id == id)
            {
                return items[i];
            }
        }
        return null;
    }

    public Category GetByName(string name)
    {
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i].Name == name)
            {
                return items[i];
            }
        }
        return null;
    }

    public List<Category> GetByDate(DateTime date)
    {
        List<Category> result = new List<Category>();
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i].CreatedAt.Date == date.Date)
            {
                result.Add(items[i]);
            }
        }
        return result;
    }

    public void Delete(int id)
    {
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i].Id == id)
            {
                items.RemoveAt(i);
                return;
            }
        }
    }
}

// ========================homeTask==================



public static class GeometryCalculator
{
    public static double CalcCircleArea(double radius)
    {
        return Math.PI * radius * radius;
    }

    public static double CalcCirclePerimeter(double radius)
    {
        return 2 * Math.PI * radius;
    }

    public static double CalcRectangleArea(double length, double width)
    {
        return length * width;
    }

    public static double CalcRectanglePerimeter(double length, double width)
    {
        return 2 * (length + width);
    }

    public static double CalcTriangleArea(double baseLength, double height)
    {
        return 0.5 * baseLength * height;
    }

    public static double CalcTrianglePerimeter(double side1, double side2, double side3)
    {
        return side1 + side2 + side3;
    }
}


