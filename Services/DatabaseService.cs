using SQLite;

namespace SampleAppV2;

public class DatabaseService
{
    private SQLiteAsyncConnection _db;
    private bool _initialized = false;

    // 🔧 Initialize database
    public async Task Init()
    {
        if (_initialized) return;

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "social.db");

        _db = new SQLiteAsyncConnection(dbPath);

        // Create tables
        await _db.CreateTableAsync<SocialFeed>();
        await _db.CreateTableAsync<Comment>();

        _initialized = true;
    }

    // =========================
    // POSTS
    // =========================

    public async Task<List<SocialFeed>> GetPostsAsync()
    {
        await Init();
        return await _db.Table<SocialFeed>()
                        .OrderByDescending(p => p.PublishedDateTime)
                        .ToListAsync();
    }

    public async Task<int> AddPostAsync(SocialFeed post)
    {
        await Init();
        return await _db.InsertAsync(post);
    }

    public async Task<int> DeletePostAsync(SocialFeed post)
    {
        await Init();
        return await _db.DeleteAsync(post);
    }

    // =========================
    // COMMENTS
    // =========================

    public async Task<List<Comment>> GetCommentsAsync(int postId)
    {
        await Init();
        return await _db.Table<Comment>()
                        .Where(c => c.PostId == postId)
                        .OrderBy(c => c.Date)
                        .ToListAsync();
    }

    public async Task<int> AddCommentAsync(Comment comment)
    {
        await Init();
        return await _db.InsertAsync(comment);
    }

    public async Task<int> DeleteCommentAsync(Comment comment)
    {
        await Init();
        return await _db.DeleteAsync(comment);
    }

    // =========================
    // DEBUG / RESET (optional)
    // =========================

    public async Task ResetDatabaseAsync()
    {
        await Init();

        await _db.DeleteAllAsync<SocialFeed>();
        await _db.DeleteAllAsync<Comment>();
    }
}