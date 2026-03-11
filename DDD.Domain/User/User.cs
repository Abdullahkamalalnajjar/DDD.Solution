using DDD.Domain.Common;
using DDD.Domain.Enums;

namespace DDD.Domain.User
{
    public sealed class User : Entity
    {
        public string? Name { get; private set; }

        public string? Email { get; private set; }

        public Role Role { get; private set; }
    }
}
