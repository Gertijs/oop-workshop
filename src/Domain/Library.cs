using SonderborgLibrary.Domain.Media;
using SonderborgLibrary.Domain.User;

namespace SonderborgLibrary.Domain;

public class Library
{
    private readonly List<Media.Media> _media = new List<Media.Media>();
    private readonly List<User.User> _users = new List<User.User>();

    public List<Media.Media> GetAllMedia()
    {
        return _media;
    }

    public List<User.User> GetAllUsers()
    {
        return _users;
    }

    public Media.Media GetMediaById(int id)
    {
        foreach (Media.Media m in _media)
        {
            if (m.Id == id) return m;
        }
        throw new KeyNotFoundException("Media not found.");
    }

    public void AddMedia(Media.Media item)
    {
        _media.Add(item);
    }

    public void RemoveMedia(int id)
    {
        Media.Media item = GetMediaById(id);
        _media.Remove(item);
    }

    public void AddUser(User.User user)
    {
        _users.Add(user);
    }

    public void RemoveUser(string ssn)
    {
        foreach (User.User u in _users)
        {
            if (u.SocialSecurityNumber == ssn)
            {
                _users.Remove(u);
                return;
            }
        }
        throw new KeyNotFoundException("User not found.");
    }
}