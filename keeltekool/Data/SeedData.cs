using keeltekool.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace keeltekool.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Rakenda migratsioone
            await context.Database.MigrateAsync();

            // Loo rollid
            string[] roles = { "Admin", "Opetaja", "Opilane" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // Loo admin kasutaja
            if (await userManager.FindByEmailAsync("admin@keeltekool.ee") == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = "admin@keeltekool.ee",
                    Email = "admin@keeltekool.ee",
                    Nimi = "Direktor Admin",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(admin, "Admin123!");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(admin, "Admin");
            }

            // Loo test õpetaja kasutaja
            ApplicationUser? mariUser = await userManager.FindByEmailAsync("mari@keeltekool.ee");
            if (mariUser == null)
            {
                mariUser = new ApplicationUser
                {
                    UserName = "mari@keeltekool.ee",
                    Email = "mari@keeltekool.ee",
                    Nimi = "Mari Maasikas",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(mariUser, "Opetaja123!");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(mariUser, "Opetaja");
            }

            // Loo teine õpetaja
            ApplicationUser? peeterUser = await userManager.FindByEmailAsync("peeter@keeltekool.ee");
            if (peeterUser == null)
            {
                peeterUser = new ApplicationUser
                {
                    UserName = "peeter@keeltekool.ee",
                    Email = "peeter@keeltekool.ee",
                    Nimi = "Peeter Pärn",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(peeterUser, "Opetaja123!");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(peeterUser, "Opetaja");
            }

            // Loo test õpilane
            if (await userManager.FindByEmailAsync("jaan@keeltekool.ee") == null)
            {
                var jaan = new ApplicationUser
                {
                    UserName = "jaan@keeltekool.ee",
                    Email = "jaan@keeltekool.ee",
                    Nimi = "Jaan Tamm",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(jaan, "Opilane123!");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(jaan, "Opilane");
            }

            // Loo õpetajate profiilid
            if (!await context.Opetajad.AnyAsync())
            {
                var mariPersoon = new Opetaja
                {
                    Nimi = "Mari Maasikas",
                    Kvalifikatsioon = "Saksa filoloogia magistrikraad, 10+ aastat kogemust",
                    FotoPath = null,
                    ApplicationUserId = mariUser?.Id
                };
                var peeterPersoon = new Opetaja
                {
                    Nimi = "Peeter Pärn",
                    Kvalifikatsioon = "Prantsuse ja inglise filoloogia, Cambridge'i sertifikaat",
                    FotoPath = null,
                    ApplicationUserId = peeterUser?.Id
                };
                context.Opetajad.AddRange(mariPersoon, peeterPersoon);
                await context.SaveChangesAsync();
            }

            // Loo keelekursused
            if (!await context.Keelekursused.AnyAsync())
            {
                var kursused = new List<Keelekursus>
                {
                    new() { Nimetus = "Saksa keel algajatele", Keel = "Saksa", Tase = "A1", Kirjeldus = "Alustame nullist. Õpid saksa keele põhialuseid igapäevaseks suhtlemiseks." },
                    new() { Nimetus = "Saksa keel edasijõudnutele", Keel = "Saksa", Tase = "B1", Kirjeldus = "Arendad oma saksa keele oskust vestelmiseks ja kirjutamiseks." },
                    new() { Nimetus = "Prantsuse keel algajatele", Keel = "Prantsuse", Tase = "A1", Kirjeldus = "Tutvumine prantsuse keele ja kultuuriga. Põhisõnavara ja fraasid." },
                    new() { Nimetus = "Inglise keel ärikontekstis", Keel = "Inglise", Tase = "B2", Kirjeldus = "Äriinglise keel: läbirääkimised, e-kirjad, presentatsioonid." },
                    new() { Nimetus = "Hispaania keel algajatele", Keel = "Hispaania", Tase = "A1", Kirjeldus = "Hispaania keele alused. Grammatika, hääldus ja põhisõnavara." },
                    new() { Nimetus = "Vene keel algajatele", Keel = "Vene", Tase = "A2", Kirjeldus = "Vene keele põhikursus eestlastele. Kirill, grammatika, vestlus." },
                };
                context.Keelekursused.AddRange(kursused);
                await context.SaveChangesAsync();
            }

            // Loo koolitused
            if (!await context.Koolitused.AnyAsync())
            {
                var opetajad = await context.Opetajad.ToListAsync();
                var kursused = await context.Keelekursused.ToListAsync();

                if (opetajad.Count >= 2 && kursused.Count >= 4)
                {
                    var koolitused = new List<Koolitus>
                    {
                        new() { KeelekursusId = kursused[0].Id, OpetajaId = opetajad[0].Id, AlgusKuupaev = new DateTime(2026, 3, 15), LoppKuupaev = new DateTime(2026, 6, 15), Hind = 250, MaxOsalejaid = 10 },
                        new() { KeelekursusId = kursused[1].Id, OpetajaId = opetajad[0].Id, AlgusKuupaev = new DateTime(2026, 4, 1), LoppKuupaev = new DateTime(2026, 7, 1), Hind = 300, MaxOsalejaid = 8 },
                        new() { KeelekursusId = kursused[2].Id, OpetajaId = opetajad[1].Id, AlgusKuupaev = new DateTime(2026, 3, 20), LoppKuupaev = new DateTime(2026, 6, 20), Hind = 250, MaxOsalejaid = 12 },
                        new() { KeelekursusId = kursused[3].Id, OpetajaId = opetajad[1].Id, AlgusKuupaev = new DateTime(2026, 4, 5), LoppKuupaev = new DateTime(2026, 7, 5), Hind = 350, MaxOsalejaid = 6 },
                    };
                    context.Koolitused.AddRange(koolitused);
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}
