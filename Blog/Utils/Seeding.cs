using Blog.Configuration.Constants;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Blog.Utils
{
    public static class Seeding
    {
        private static List<string> roles = new()
        {
            RoleConstants.Admin,
            RoleConstants.EntryCRUD,
            RoleConstants.CommentEraser
        };

        public static void Apply(DbContext context, bool _)
        {
            foreach (var role in roles)
            {
                var rolDb = context.Set<IdentityRole>()
                    .FirstOrDefault(rdb => rdb.Name!.Equals(role));

                if(rolDb is null)
                {
                    context.Set<IdentityRole>().Add(new IdentityRole()
                    {
                        Name = role,
                        NormalizedName = role.ToUpper()
                    });
                    context.SaveChanges();
                }
            }    
        }

        public static async Task ApplyAsync(DbContext context, bool _,
            CancellationToken cancellationToken)
        {
            foreach (var role in roles)
            {
                var rolDb = await context.Set<IdentityRole>()
                    .FirstOrDefaultAsync(rdb => rdb.Name!.Equals(role));

                if (rolDb is null)
                {
                    context.Set<IdentityRole>().Add(new IdentityRole()
                    {
                        Name = role,
                        NormalizedName = role.ToUpper()
                    });
                    await context.SaveChangesAsync(cancellationToken);
                }
            }
        }
    }
}
