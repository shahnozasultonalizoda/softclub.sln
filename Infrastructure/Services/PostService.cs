using Domain.Models;

namespace Infrastructure.Services;

public class PostService
{
    private List<Post> Posts = [];
    public List<Post> GetPosts()
    {
        return Posts;
    }
    public void AddPost(Post post)
    {
        Posts.Add(post);
    }
    public void UpdatePost(Post post)
    {
        foreach(var item in Posts)
        {
            if (item.Id == post.Id)
            {
                item.Title = post.Title;
                item.Description = post.Description;
                item.VoteAmount = post.VoteAmount;
                item.CreatedAt = post.CreatedAt;
                return;
            }
        }
    }
    public void Delete(int id)
    {
        foreach(var item in Posts)
        {
            if (item.Id == id)
            {
                Posts.Remove(item);
                return;
            }
        }
    }
}
