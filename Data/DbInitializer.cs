using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using G2AspNet.Models;

namespace G2AspNet.Data;

/// <summary>Recrea la base de datos desde las entidades y prepara roles y cuentas demo.</summary>
public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        // Proyecto de clase sin migraciones: la base se borra y se vuelve a crear
        // desde las entidades en cada arranque (como create-drop con H2 en Spring).
        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();

        var configuration = services.GetRequiredService<IConfiguration>();
        if (!configuration.GetValue("SeedData:Enabled", true))
        {
            return;
        }

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        await EnsureRoleAsync(roleManager, RoleNames.Admin);
        await EnsureRoleAsync(roleManager, RoleNames.Teacher);
        await EnsureRoleAsync(roleManager, RoleNames.Student);
        await EnsureRoleAsync(roleManager, RoleNames.Gestor);

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        await EnsureUserAsync(
            userManager,
            username: "admin",
            email: "admin@g2.local",
            displayName: "Administrador",
            password: "Admin123!",
            role: RoleNames.Admin);
        await EnsureUserAsync(
            userManager,
            username: "user",
            email: "user@g2.local",
            displayName: "Profesor1",
            password: "User123!",
            role: RoleNames.Teacher);
        await EnsureUserAsync(
            userManager,
            username: "student",
            email: "student@g2.local",
            displayName: "Alumno1",
            password: "Student123!",
            role: RoleNames.Student);
        // Segundo profesor y dos alumnos más, para repartir cursos, matrículas, notas y asistencias.
        await EnsureUserAsync(
            userManager,
            username: "teacher",
            email: "teacher@g2.local",
            displayName: "Profesor2",
            password: "Teacher123!",
            role: RoleNames.Teacher);
        await EnsureUserAsync(
            userManager,
            username: "student2",
            email: "student2@g2.local",
            displayName: "Alumno2",
            password: "Student123!",
            role: RoleNames.Student);
        await EnsureUserAsync(
            userManager,
            username: "student3",
            email: "student3@g2.local",
            displayName: "Alumno3",
            password: "Student123!",
            role: RoleNames.Student);
        await EnsureUserAsync(
            userManager,
            username: "gestor",
            email: "gestor@g2.local",
            displayName: "Gestor",
            password: "Gestor123!",
            role: RoleNames.Gestor);

        // Cuentas demo ya creadas: "user" y "teacher" son profesores; "student", "student2" y "student3", alumnos.
        var teacher1 = context.Users.First(u => u.UserName == "user");
        var teacher2 = context.Users.First(u => u.UserName == "teacher");
        var student1 = context.Users.First(u => u.UserName == "student");
        var student2 = context.Users.First(u => u.UserName == "student2");
        var student3 = context.Users.First(u => u.UserName == "student3");

        if (!context.Academies.Any())
        {
            context.Academies.AddRange(
                new Academy { Name = "Adecco School", Description = "Compañía especializada en recursos humanos y formación profesional.", Address = "Calle de la Innovación, 12", City = "Madrid", AutonomousCommunity = AutonomousCommunityType.ComunidadDeMadrid, Phone = "+34 912 345 678", ImageFileName = "placeholder2.jpg" },
                new Academy { Name = "España Educa", Description = "Centro dedicado a la formación online y presencial para estudiantes y profesionales.", Address = "Avenida del Conocimiento, 45", City = "Barcelona", AutonomousCommunity = AutonomousCommunityType.Cataluna, Phone = "+34 934 567 890", ImageFileName = "placeholder3.jpg" },
                new Academy { Name = "Instituto de Tecnología Aplicada", Description = "Academia experimental utilizada para pruebas y validaciones de la aplicación.", Address = "Calle del Camuflaje, 1", City = "Madrid", AutonomousCommunity = AutonomousCommunityType.ComunidadDeMadrid, Phone = "+34 912 345 678", ImageFileName = "placeholder1.jpg" },
                new Academy { Name = "Tech Masters", Description = "Escuela enfocada en programación, desarrollo web y nuevas tecnologías.", Address = "Avenida de la Tecnología, 100", City = "Barcelona", AutonomousCommunity = AutonomousCommunityType.Cataluna, Phone = "+34 934 567 890", ImageFileName = "placeholder3.jpg" },
                new Academy { Name = "Business Academy", Description = "Formación especializada en gestión empresarial, finanzas y liderazgo.", Address = "Calle del Negocio, 25", City = "Valencia", AutonomousCommunity = AutonomousCommunityType.ComunidadValenciana, Phone = "+34 963 123 456", ImageFileName = "placeholder2.jpg" },
                new Academy { Name = "Digital Skills Hub", Description = "Centro de capacitación en marketing digital, SEO y analítica web.", Address = "Avenida de los Datos, 75", City = "Sevilla", AutonomousCommunity = AutonomousCommunityType.Andalucia, Phone = "+34 954 987 654", ImageFileName = "placeholder1.jpg" },
                new Academy { Name = "Creative Design Lab", Description = "Academia centrada en diseño gráfico, UX/UI e ilustración digital.", Address = "Calle del Diseño, 50", City = "Bilbao", AutonomousCommunity = AutonomousCommunityType.PaisVasco, Phone = "+34 944 111 222", ImageFileName = "placeholder3.jpg" },
                new Academy { Name = "Future Coders", Description = "Programas formativos para desarrolladores junior y perfiles tecnológicos.", Address = "Avenida de la Tecnología, 150", City = "Málaga", AutonomousCommunity = AutonomousCommunityType.Andalucia, Phone = "+34 952 345 678", ImageFileName = "placeholder2.jpg" },
                new Academy { Name = "Global Languages", Description = "Escuela de idiomas con cursos de inglés, francés y alemán.", Address = "Calle del Idioma, 30", City = "Madrid", AutonomousCommunity = AutonomousCommunityType.ComunidadDeMadrid, Phone = "+34 912 345 678", ImageFileName = "placeholder1.jpg" },
                new Academy { Name = "Health Learning Center", Description = "Academia especializada en formación sanitaria y bienestar personal.", Address = "Avenida de la Salud, 20", City = "Zaragoza", AutonomousCommunity = AutonomousCommunityType.Aragon, Phone = "+34 976 123 456", ImageFileName = "placeholder3.jpg" },
                new Academy { Name = "Industrial Training", Description = "Centro de formación técnica para sectores industriales y productivos.", Address = "Calle Industrial, 10", City = "Vigo", AutonomousCommunity = AutonomousCommunityType.Galicia, Phone = "+34 986 789 012", ImageFileName = "placeholder2.jpg" },
                new Academy { Name = "Data Science Academy", Description = "Cursos avanzados de análisis de datos, IA y aprendizaje automático.", Address = "Avenida de los Datos, 80", City = "Barcelona", AutonomousCommunity = AutonomousCommunityType.Cataluna, Phone = "+34 934 567 890", ImageFileName = "placeholder1.jpg" },
                new Academy { Name = "Green Energy School", Description = "Formación en energías renovables, sostenibilidad y medio ambiente.", Address = "Calle de la Energía, 40", City = "Pamplona", AutonomousCommunity = AutonomousCommunityType.Navarra, Phone = "+34 948 567 890", ImageFileName = "placeholder3.jpg" },
                new Academy { Name = "Hospitality Experts", Description = "Academia orientada al turismo, hostelería y atención al cliente.", Address = "Avenida del Turismo, 60", City = "Palma de Mallorca", AutonomousCommunity = AutonomousCommunityType.IslasBaleares, Phone = "+34 971 234 567", ImageFileName = "placeholder2.jpg" },
                new Academy { Name = "Cyber Security Hub", Description = "Centro especializado en ciberseguridad, redes y protección de sistemas.", Address = "Calle de la Seguridad, 25", City = "Alicante", AutonomousCommunity = AutonomousCommunityType.ComunidadValenciana, Phone = "+34 965 432 109", ImageFileName = "placeholder1.jpg" },
                new Academy { Name = "Innovation Academy", Description = "Escuela de innovación, emprendimiento y gestión de proyectos digitales.", Address = "Avenida de la Innovación, 100", City = "Granada", AutonomousCommunity = AutonomousCommunityType.Andalucia, Phone = "+34 958 765 432", ImageFileName = "placeholder3.jpg" }
            );

            context.SaveChanges();
        }

        if (!context.Classrooms.Any())
        {
            var adeccoSchool = context.Academies.First(a => a.Name == "Adecco School");
            var espanaEduca = context.Academies.First(a => a.Name == "España Educa");
            var institutoTecnologia = context.Academies.First(a => a.Name == "Instituto de Tecnología Aplicada");
            var techMasters = context.Academies.First(a => a.Name == "Tech Masters");
            var businessAcademy = context.Academies.First(a => a.Name == "Business Academy");
            var digitalSkillsHub = context.Academies.First(a => a.Name == "Digital Skills Hub");
            var creativeDesignLab = context.Academies.First(a => a.Name == "Creative Design Lab");
            var futureCoders = context.Academies.First(a => a.Name == "Future Coders");
            var globalLanguages = context.Academies.First(a => a.Name == "Global Languages");
            var dataScienceAcademy = context.Academies.First(a => a.Name == "Data Science Academy");
            var cyberSecurityHub = context.Academies.First(a => a.Name == "Cyber Security Hub");
            var healthLearningCenter = context.Academies.First(a => a.Name == "Health Learning Center");
            var industrialTraining = context.Academies.First(a => a.Name == "Industrial Training");
            var greenEnergySchool = context.Academies.First(a => a.Name == "Green Energy School");
            var hospitalityExperts = context.Academies.First(a => a.Name == "Hospitality Experts");
            var innovationAcademy = context.Academies.First(a => a.Name == "Innovation Academy");

            context.Classrooms.AddRange(
                new Classroom { Name = "Primer Año", Capacity = 30, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = adeccoSchool },
                new Classroom { Name = "Segundo Año", Capacity = 25, ClassroomType = ClassroomType.InPerson, IsActive = false, Academy = adeccoSchool },
                new Classroom { Name = "Adecco Online", Capacity = 15, ClassroomType = ClassroomType.Online, MeetingUrl = "https://meet.adecco.com/aula1", IsActive = true, Academy = adeccoSchool },
                new Classroom { Name = "Sala Norte", Capacity = 28, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = adeccoSchool },

                new Classroom { Name = "Historia Moderna", Capacity = 40, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = espanaEduca },
                new Classroom { Name = "Matemáticas A", Capacity = 32, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = espanaEduca },
                new Classroom { Name = "Lengua Castellana", Capacity = 30, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = espanaEduca },
                new Classroom { Name = "Aula Virtual ESO", Capacity = 50, ClassroomType = ClassroomType.Online, MeetingUrl = "https://campus.espanaeduca.es/eso", IsActive = true, Academy = espanaEduca },

                new Classroom { Name = "Aula de Programación", Capacity = 15, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = institutoTecnologia },
                new Classroom { Name = "Laboratorio de Redes", Capacity = 18, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = institutoTecnologia },
                new Classroom { Name = "Laboratorio de Sistemas", Capacity = 25, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = institutoTecnologia },
                new Classroom { Name = "Campus Virtual de Informática", Capacity = 30, ClassroomType = ClassroomType.Online, MeetingUrl = "https://meet.example.com/informatica", IsActive = true, Academy = institutoTecnologia },

                new Classroom { Name = "Programación Web", Capacity = 24, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = techMasters },
                new Classroom { Name = "Angular Lab", Capacity = 20, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = techMasters },
                new Classroom { Name = "NET Advanced", Capacity = 18, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = techMasters },
                new Classroom { Name = "DevOps Online", Capacity = 30, ClassroomType = ClassroomType.Online, MeetingUrl = "https://techmasters.com/devops", IsActive = true, Academy = techMasters },

                new Classroom { Name = "Finanzas 101", Capacity = 25, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = businessAcademy },
                new Classroom { Name = "Dirección Estratégica", Capacity = 22, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = businessAcademy },
                new Classroom { Name = "Gestión de Equipos", Capacity = 20, ClassroomType = ClassroomType.InPerson, IsActive = false, Academy = businessAcademy },
                new Classroom { Name = "MBA Virtual", Capacity = 45, ClassroomType = ClassroomType.Online, MeetingUrl = "https://businessacademy.edu/mba", IsActive = true, Academy = businessAcademy },

                new Classroom { Name = "SEO Fundamentals", Capacity = 16, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = digitalSkillsHub },
                new Classroom { Name = "Google Ads Pro", Capacity = 18, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = digitalSkillsHub },
                new Classroom { Name = "Social Media Lab", Capacity = 20, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = digitalSkillsHub },
                new Classroom { Name = "Marketing Online", Capacity = 35, ClassroomType = ClassroomType.Online, MeetingUrl = "https://dshub.es/online", IsActive = true, Academy = digitalSkillsHub },

                new Classroom { Name = "Diseño UX", Capacity = 15, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = creativeDesignLab },
                new Classroom { Name = "Diseño UI", Capacity = 15, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = creativeDesignLab },
                new Classroom { Name = "Figma Studio", Capacity = 20, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = creativeDesignLab },
                new Classroom { Name = "Arte Digital", Capacity = 25, ClassroomType = ClassroomType.InPerson, IsActive = false, Academy = creativeDesignLab },

                new Classroom { Name = "Coding Basics", Capacity = 30, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = futureCoders },
                new Classroom { Name = "Java Essentials", Capacity = 24, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = futureCoders },
                new Classroom { Name = "Python Lab", Capacity = 20, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = futureCoders },
                new Classroom { Name = "Bootcamp Remote", Capacity = 40, ClassroomType = ClassroomType.Online, MeetingUrl = "https://futurecoders.dev/remote", IsActive = true, Academy = futureCoders },

                new Classroom { Name = "English A1", Capacity = 22, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = globalLanguages },
                new Classroom { Name = "English C1", Capacity = 18, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = globalLanguages },
                new Classroom { Name = "French B1", Capacity = 20, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = globalLanguages },
                new Classroom { Name = "German Online", Capacity = 30, ClassroomType = ClassroomType.Online, MeetingUrl = "https://languages.global/german", IsActive = true, Academy = globalLanguages },

                new Classroom { Name = "Machine Learning", Capacity = 20, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = dataScienceAcademy },
                new Classroom { Name = "Data Analytics", Capacity = 25, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = dataScienceAcademy },
                new Classroom { Name = "Power BI Lab", Capacity = 18, ClassroomType = ClassroomType.InPerson, IsActive = false, Academy = dataScienceAcademy },
                new Classroom { Name = "Big Data Online", Capacity = 45, ClassroomType = ClassroomType.Online, MeetingUrl = "https://datascience.academy/bigdata", IsActive = true, Academy = dataScienceAcademy },

                new Classroom { Name = "Ethical Hacking", Capacity = 16, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = cyberSecurityHub },
                new Classroom { Name = "Network Security", Capacity = 22, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = cyberSecurityHub },
                new Classroom { Name = "SOC Operations", Capacity = 18, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = cyberSecurityHub },
                new Classroom { Name = "Cyber Range", Capacity = 30, ClassroomType = ClassroomType.Online, MeetingUrl = "https://cyberhub.org/range", IsActive = true, Academy = cyberSecurityHub },

                // Un aula para cada academia que aún no tenía ninguna.
                new Classroom { Name = "Sala de Simulación", Capacity = 20, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = healthLearningCenter },
                new Classroom { Name = "Taller de Mantenimiento", Capacity = 15, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = industrialTraining },
                new Classroom { Name = "Laboratorio Solar", Capacity = 18, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = greenEnergySchool },
                new Classroom { Name = "Aula de Cocina", Capacity = 20, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = hospitalityExperts },
                new Classroom { Name = "Innovation Lab", Capacity = 25, ClassroomType = ClassroomType.InPerson, IsActive = true, Academy = innovationAcademy }
            );

            context.SaveChanges();
        }

        if (!context.Courses.Any())
        {
            // Las referencias se declaran en este ámbito porque las variables
            // usadas al crear las aulas pertenecen a un bloque distinto.
            var adeccoSchool = context.Academies.First(a => a.Name == "Adecco School");
            var espanaEduca = context.Academies.First(a => a.Name == "España Educa");
            var institutoTecnologia = context.Academies.First(a => a.Name == "Instituto de Tecnología Aplicada");
            var techMasters = context.Academies.First(a => a.Name == "Tech Masters");
            var businessAcademy = context.Academies.First(a => a.Name == "Business Academy");
            var digitalSkillsHub = context.Academies.First(a => a.Name == "Digital Skills Hub");
            var creativeDesignLab = context.Academies.First(a => a.Name == "Creative Design Lab");
            var futureCoders = context.Academies.First(a => a.Name == "Future Coders");
            var globalLanguages = context.Academies.First(a => a.Name == "Global Languages");
            var dataScienceAcademy = context.Academies.First(a => a.Name == "Data Science Academy");
            var cyberSecurityHub = context.Academies.First(a => a.Name == "Cyber Security Hub");
            var healthLearningCenter = context.Academies.First(a => a.Name == "Health Learning Center");
            var industrialTraining = context.Academies.First(a => a.Name == "Industrial Training");
            var greenEnergySchool = context.Academies.First(a => a.Name == "Green Energy School");
            var hospitalityExperts = context.Academies.First(a => a.Name == "Hospitality Experts");
            var innovationAcademy = context.Academies.First(a => a.Name == "Innovation Academy");

            context.Courses.AddRange(
                new Course { Name = "Primeros pasos en la gestión de personas", Description = "Fundamentos de selección, acogida y desarrollo profesional.", Level = CourseLevel.Beginner, Price = 180, StartDate = new DateOnly(2026, 11, 3), EndDate = new DateOnly(2026, 12, 1), MaxStudents = 25, Status = CourseStatus.Open, AcademyId = adeccoSchool.Id },
                new Course { Name = "Historia de España en movimiento", Description = "Recorrido por los cambios sociales y culturales de la España contemporánea.", Level = CourseLevel.Intermediate, Price = 210, StartDate = new DateOnly(2026, 11, 5), EndDate = new DateOnly(2026, 12, 10), MaxStudents = 30, Status = CourseStatus.Open, AcademyId = espanaEduca.Id },
                new Course { Name = "Programación con Python desde cero", Description = "Fundamentos de programación, estructuras de control y resolución de problemas con Python.", Level = CourseLevel.Beginner, Price = 240, StartDate = new DateOnly(2026, 11, 9), EndDate = new DateOnly(2026, 12, 14), MaxStudents = 15, Status = CourseStatus.Open, AcademyId = institutoTecnologia.Id },
                new Course { Name = "Interfaces web con componentes modernos", Description = "Construcción de interfaces mantenibles con componentes reutilizables.", Level = CourseLevel.Intermediate, Price = 320, StartDate = new DateOnly(2026, 11, 10), EndDate = new DateOnly(2027, 1, 12), MaxStudents = 24, Status = CourseStatus.Open, AcademyId = techMasters.Id },

                new Course { Name = "Finanzas para decisiones valientes", Description = "Presupuestos, tesorería y lectura de indicadores para pequeños negocios.", Level = CourseLevel.Beginner, Price = 220, StartDate = new DateOnly(2026, 11, 12), EndDate = new DateOnly(2026, 12, 17), MaxStudents = 25, Status = CourseStatus.Open, AcademyId = businessAcademy.Id },
                new Course { Name = "SEO con brújula y palabras clave", Description = "Planificación de contenidos y posicionamiento orgánico con criterio.", Level = CourseLevel.Intermediate, Price = 260, StartDate = new DateOnly(2026, 11, 16), EndDate = new DateOnly(2026, 12, 21), MaxStudents = 16, Status = CourseStatus.Open, AcademyId = digitalSkillsHub.Id },
                new Course { Name = "Prototipos que cuentan historias", Description = "Diseño de experiencias y prototipos navegables centrados en las personas.", Level = CourseLevel.Intermediate, Price = 280, StartDate = new DateOnly(2026, 11, 18), EndDate = new DateOnly(2027, 1, 20), MaxStudents = 20, Status = CourseStatus.Open, AcademyId = creativeDesignLab.Id },
                new Course { Name = "Código limpio para mentes curiosas", Description = "Bases sólidas de programación, pruebas y buenas prácticas.", Level = CourseLevel.Beginner, Price = 240, StartDate = new DateOnly(2026, 11, 23), EndDate = new DateOnly(2027, 1, 18), MaxStudents = 30, Status = CourseStatus.Open, AcademyId = futureCoders.Id },

                new Course { Name = "English for the next challenge", Description = "Inglés práctico para entrevistas, reuniones y proyectos internacionales.", Level = CourseLevel.Intermediate, Price = 230, StartDate = new DateOnly(2026, 11, 24), EndDate = new DateOnly(2027, 1, 26), MaxStudents = 22, Status = CourseStatus.Open, AcademyId = globalLanguages.Id },
                new Course { Name = "Primeros auxilios en acción", Description = "Respuesta inicial ante emergencias habituales en el entorno laboral.", Level = CourseLevel.Beginner, Price = 190, StartDate = new DateOnly(2026, 12, 1), EndDate = new DateOnly(2026, 12, 22), MaxStudents = 20, Status = CourseStatus.Open, AcademyId = healthLearningCenter.Id },
                new Course { Name = "Mantenimiento industrial sin secretos", Description = "Principios de mantenimiento preventivo para instalaciones y maquinaria.", Level = CourseLevel.Intermediate, Price = 310, StartDate = new DateOnly(2026, 12, 2), EndDate = new DateOnly(2027, 1, 28), MaxStudents = 24, Status = CourseStatus.Open, AcademyId = industrialTraining.Id },
                new Course { Name = "Datos que explican el mundo", Description = "Introducción al análisis exploratorio y a la comunicación de resultados.", Level = CourseLevel.Beginner, Price = 300, StartDate = new DateOnly(2026, 12, 3), EndDate = new DateOnly(2027, 1, 21), MaxStudents = 25, Status = CourseStatus.Open, AcademyId = dataScienceAcademy.Id },

                new Course { Name = "Energía solar desde el tejado", Description = "Diseño básico de instalaciones solares y cálculo de rendimiento.", Level = CourseLevel.Intermediate, Price = 270, StartDate = new DateOnly(2026, 12, 7), EndDate = new DateOnly(2027, 1, 25), MaxStudents = 20, Status = CourseStatus.Open, AcademyId = greenEnergySchool.Id },
                new Course { Name = "Anfitriones que dejan huella", Description = "Comunicación, hospitalidad y resolución de situaciones con clientes.", Level = CourseLevel.Beginner, Price = 180, StartDate = new DateOnly(2026, 12, 9), EndDate = new DateOnly(2027, 1, 13), MaxStudents = 25, Status = CourseStatus.Open, AcademyId = hospitalityExperts.Id },
                new Course { Name = "Defensa digital para equipos", Description = "Hábitos y controles esenciales para proteger cuentas y dispositivos.", Level = CourseLevel.Beginner, Price = 250, StartDate = new DateOnly(2026, 12, 10), EndDate = new DateOnly(2027, 1, 14), MaxStudents = 16, Status = CourseStatus.Open, AcademyId = cyberSecurityHub.Id },
                new Course { Name = "Ideas con rumbo de proyecto", Description = "De la intuición inicial a un plan de proyecto comprobable.", Level = CourseLevel.Beginner, Price = 210, StartDate = new DateOnly(2026, 12, 14), EndDate = new DateOnly(2027, 1, 18), MaxStudents = 22, Status = CourseStatus.Open, AcademyId = innovationAcademy.Id },

                new Course { Name = "Entrevistas que encuentran talento", Description = "Preparación de entrevistas estructuradas y evaluación responsable.", Level = CourseLevel.Advanced, Price = 260, StartDate = new DateOnly(2027, 1, 11), EndDate = new DateOnly(2027, 2, 8), MaxStudents = 20, Status = CourseStatus.Open, AcademyId = adeccoSchool.Id },
                new Course { Name = "Matemáticas para resolver problemas", Description = "Estrategias prácticas para razonar, estimar y comprobar resultados.", Level = CourseLevel.Beginner, Price = 170, StartDate = new DateOnly(2027, 1, 12), EndDate = new DateOnly(2027, 2, 9), MaxStudents = 32, Status = CourseStatus.Open, AcademyId = espanaEduca.Id },
                new Course { Name = "Redes y administración de sistemas", Description = "Configuración de redes, servicios básicos y administración de sistemas informáticos.", Level = CourseLevel.Intermediate, Price = 260, StartDate = new DateOnly(2027, 1, 13), EndDate = new DateOnly(2027, 2, 17), MaxStudents = 18, Status = CourseStatus.Open, AcademyId = institutoTecnologia.Id },
                new Course { Name = "Servicios web con .NET", Description = "Diseño de APIs y servicios robustos para aplicaciones conectadas.", Level = CourseLevel.Advanced, Price = 360, StartDate = new DateOnly(2027, 1, 18), EndDate = new DateOnly(2027, 3, 2), MaxStudents = 18, Status = CourseStatus.Open, AcademyId = techMasters.Id },

                new Course { Name = "Liderazgo sereno en tiempos de cambio", Description = "Herramientas para coordinar equipos y tomar decisiones con claridad.", Level = CourseLevel.Intermediate, Price = 290, StartDate = new DateOnly(2027, 1, 20), EndDate = new DateOnly(2027, 2, 24), MaxStudents = 22, Status = CourseStatus.Open, AcademyId = businessAcademy.Id },
                new Course { Name = "Campañas digitales con propósito", Description = "Planificación, segmentación y medición de campañas digitales.", Level = CourseLevel.Intermediate, Price = 280, StartDate = new DateOnly(2027, 1, 21), EndDate = new DateOnly(2027, 2, 25), MaxStudents = 18, Status = CourseStatus.Open, AcademyId = digitalSkillsHub.Id },
                new Course { Name = "Tipografía, color y jerarquía visual", Description = "Decisiones visuales para crear piezas claras, atractivas y coherentes.", Level = CourseLevel.Beginner, Price = 230, StartDate = new DateOnly(2027, 1, 25), EndDate = new DateOnly(2027, 2, 22), MaxStudents = 15, Status = CourseStatus.Open, AcademyId = creativeDesignLab.Id },
                new Course { Name = "Java para construir soluciones", Description = "Programación orientada a objetos y resolución de problemas reales.", Level = CourseLevel.Intermediate, Price = 310, StartDate = new DateOnly(2027, 1, 27), EndDate = new DateOnly(2027, 3, 10), MaxStudents = 24, Status = CourseStatus.Open, AcademyId = futureCoders.Id },

                new Course { Name = "Français pour voyager et travailler", Description = "Francés funcional para viajes, atención al público y trabajo.", Level = CourseLevel.Beginner, Price = 220, StartDate = new DateOnly(2027, 2, 1), EndDate = new DateOnly(2027, 3, 8), MaxStudents = 20, Status = CourseStatus.Open, AcademyId = globalLanguages.Id },
                new Course { Name = "Bienestar y hábitos sostenibles", Description = "Rutinas saludables y prevención del desgaste en la vida diaria.", Level = CourseLevel.Beginner, Price = 160, StartDate = new DateOnly(2027, 2, 3), EndDate = new DateOnly(2027, 2, 24), MaxStudents = 25, Status = CourseStatus.Open, AcademyId = healthLearningCenter.Id },
                new Course { Name = "Soldadura y unión de materiales", Description = "Principios de seguridad y técnicas básicas de unión industrial.", Level = CourseLevel.Intermediate, Price = 340, StartDate = new DateOnly(2027, 2, 8), EndDate = new DateOnly(2027, 3, 19), MaxStudents = 18, Status = CourseStatus.Open, AcademyId = industrialTraining.Id },
                new Course { Name = "Python para explorar datos", Description = "Automatización y análisis de datos con Python desde cero.", Level = CourseLevel.Intermediate, Price = 330, StartDate = new DateOnly(2027, 2, 10), EndDate = new DateOnly(2027, 3, 24), MaxStudents = 20, Status = CourseStatus.Open, AcademyId = dataScienceAcademy.Id },

                new Course { Name = "Eficiencia energética en edificios", Description = "Medición del consumo y propuestas para reducir la huella energética.", Level = CourseLevel.Advanced, Price = 300, StartDate = new DateOnly(2027, 2, 15), EndDate = new DateOnly(2027, 3, 22), MaxStudents = 20, Status = CourseStatus.Open, AcademyId = greenEnergySchool.Id },
                new Course { Name = "Diseño de experiencias gastronómicas", Description = "Creación de propuestas memorables para restaurantes y eventos.", Level = CourseLevel.Intermediate, Price = 250, StartDate = new DateOnly(2027, 2, 17), EndDate = new DateOnly(2027, 3, 17), MaxStudents = 22, Status = CourseStatus.Open, AcademyId = hospitalityExperts.Id },
                new Course { Name = "Ethical Hacking: pensar como un atacante", Description = "Reconocimiento, amenazas y defensa desde una perspectiva responsable.", Level = CourseLevel.Advanced, Price = 390, StartDate = new DateOnly(2027, 2, 22), EndDate = new DateOnly(2027, 4, 5), MaxStudents = 16, Status = CourseStatus.Open, AcademyId = cyberSecurityHub.Id },
                new Course { Name = "Prototipado rápido de nuevos servicios", Description = "Experimentación, entrevistas y validación de ideas en poco tiempo.", Level = CourseLevel.Intermediate, Price = 270, StartDate = new DateOnly(2027, 2, 24), EndDate = new DateOnly(2027, 3, 31), MaxStudents = 20, Status = CourseStatus.Open, AcademyId = innovationAcademy.Id },

                new Course { Name = "Nóminas y relaciones laborales", Description = "Conceptos esenciales para comprender la gestión laboral cotidiana.", Level = CourseLevel.Intermediate, Price = 240, StartDate = new DateOnly(2027, 3, 1), EndDate = new DateOnly(2027, 3, 29), MaxStudents = 25, Status = CourseStatus.Open, AcademyId = adeccoSchool.Id },
                new Course { Name = "Lengua para comunicar mejor", Description = "Escritura, expresión oral y comprensión para contextos académicos.", Level = CourseLevel.Beginner, Price = 160, StartDate = new DateOnly(2027, 3, 3), EndDate = new DateOnly(2027, 3, 31), MaxStudents = 30, Status = CourseStatus.Open, AcademyId = espanaEduca.Id },
                new Course { Name = "Desarrollo web con C# y .NET", Description = "Creación de aplicaciones web con ASP.NET Core, bases de datos y servicios web.", Level = CourseLevel.Advanced, Price = 320, StartDate = new DateOnly(2027, 3, 8), EndDate = new DateOnly(2027, 4, 12), MaxStudents = 25, Status = CourseStatus.Open, AcademyId = institutoTecnologia.Id },
                new Course { Name = "DevOps para equipos pequeños", Description = "Automatización, integración continua y entregas repetibles.", Level = CourseLevel.Advanced, Price = 370, StartDate = new DateOnly(2027, 3, 10), EndDate = new DateOnly(2027, 4, 21), MaxStudents = 30, Status = CourseStatus.Open, AcademyId = techMasters.Id },

                new Course { Name = "Emprender con números claros", Description = "Modelo de negocio, costes y decisiones financieras para emprender.", Level = CourseLevel.Intermediate, Price = 270, StartDate = new DateOnly(2027, 3, 15), EndDate = new DateOnly(2027, 4, 19), MaxStudents = 25, Status = CourseStatus.Open, AcademyId = businessAcademy.Id },
                new Course { Name = "Analítica web para mejorar", Description = "Lectura de métricas y experimentos para optimizar resultados.", Level = CourseLevel.Advanced, Price = 310, StartDate = new DateOnly(2027, 3, 17), EndDate = new DateOnly(2027, 4, 14), MaxStudents = 18, Status = CourseStatus.Open, AcademyId = digitalSkillsHub.Id },
                new Course { Name = "Figma: del boceto al prototipo", Description = "Flujos, componentes y prototipos interactivos en Figma.", Level = CourseLevel.Intermediate, Price = 290, StartDate = new DateOnly(2027, 3, 22), EndDate = new DateOnly(2027, 4, 26), MaxStudents = 20, Status = CourseStatus.Open, AcademyId = creativeDesignLab.Id },
                new Course { Name = "Python para automatizar tareas", Description = "Scripts útiles para ahorrar tiempo y trabajar con archivos y datos.", Level = CourseLevel.Beginner, Price = 280, StartDate = new DateOnly(2027, 3, 24), EndDate = new DateOnly(2027, 4, 28), MaxStudents = 20, Status = CourseStatus.Open, AcademyId = futureCoders.Id },

                new Course { Name = "Deutsch im digitalen Büro", Description = "Alemán práctico para correos, reuniones y herramientas de trabajo.", Level = CourseLevel.Intermediate, Price = 230, StartDate = new DateOnly(2027, 4, 5), EndDate = new DateOnly(2027, 5, 10), MaxStudents = 30, Status = CourseStatus.Open, AcademyId = globalLanguages.Id },
                new Course { Name = "Ciencia de datos para decisiones", Description = "Modelos sencillos y visualización para convertir datos en acción.", Level = CourseLevel.Advanced, Price = 380, StartDate = new DateOnly(2027, 4, 7), EndDate = new DateOnly(2027, 5, 19), MaxStudents = 25, Status = CourseStatus.Open, AcademyId = dataScienceAcademy.Id },
                new Course { Name = "Redes industriales conectadas", Description = "Comunicación entre dispositivos y fundamentos de automatización industrial.", Level = CourseLevel.Advanced, Price = 360, StartDate = new DateOnly(2027, 4, 12), EndDate = new DateOnly(2027, 5, 24), MaxStudents = 22, Status = CourseStatus.Open, AcademyId = industrialTraining.Id },
                new Course { Name = "Innovación responsable y sostenible", Description = "Diseño de soluciones nuevas con impacto social y ambiental positivo.", Level = CourseLevel.Advanced, Price = 300, StartDate = new DateOnly(2027, 4, 14), EndDate = new DateOnly(2027, 5, 26), MaxStudents = 22, Status = CourseStatus.Open, AcademyId = innovationAcademy.Id }
            );

            context.SaveChanges();

            // Asigna placeholders a los cursos demo de forma distribuida (no secuencial 1-2-3).
            var placeholders = new[] { "placeholder1.jpg", "placeholder2.jpg", "placeholder3.jpg" };
            var phIdx = 0;
            foreach (var course in context.Courses.ToList())
            {
                course.ImageFileName = placeholders[phIdx];
                phIdx = (phIdx + 2) % 3; // salta de 2 en 2 para no ser 1,2,3,1,2,3...
            }
            context.SaveChanges();

            // Reparte los cursos anteriores entre los dos profesores demo (Id impar: uno, Id par: el otro).
            foreach (var course in context.Courses.ToList())
            {
                course.TeacherId = course.Id % 2 == 1 ? teacher1.Id : teacher2.Id;
            }

            // Cursos que ya empezaron o terminaron (para tener lecciones pasadas, notas y asistencias)
            // y dos borradores sin profesor: TeacherId es opcional y aquí se ven los dos casos.
            context.Courses.AddRange(
                new Course { Name = "Excel aplicado a recursos humanos", Description = "Hojas de cálculo para controlar plantillas, ausencias y costes de personal.", Level = CourseLevel.Beginner, Price = 150, StartDate = new DateOnly(2026, 9, 14), EndDate = new DateOnly(2026, 10, 5), MaxStudents = 20, Status = CourseStatus.Finished, AcademyId = adeccoSchool.Id, TeacherId = teacher1.Id },
                new Course { Name = "Fundamentos de SQL y bases de datos", Description = "Modelo relacional, consultas y diseño de tablas desde cero.", Level = CourseLevel.Beginner, Price = 200, StartDate = new DateOnly(2026, 9, 22), EndDate = new DateOnly(2026, 10, 20), MaxStudents = 20, Status = CourseStatus.Finished, AcademyId = techMasters.Id, TeacherId = teacher2.Id },
                new Course { Name = "Introducción a ASP.NET Core MVC", Description = "Controladores, vistas Razor y acceso a datos con Entity Framework Core.", Level = CourseLevel.Intermediate, Price = 290, StartDate = new DateOnly(2026, 10, 14), EndDate = new DateOnly(2026, 11, 25), MaxStudents = 18, Status = CourseStatus.InProgress, AcademyId = techMasters.Id, TeacherId = teacher1.Id },
                new Course { Name = "Inglés para el trabajo", Description = "Presentaciones, reuniones y correos profesionales en inglés.", Level = CourseLevel.Beginner, Price = 200, StartDate = new DateOnly(2026, 10, 15), EndDate = new DateOnly(2026, 12, 3), MaxStudents = 22, Status = CourseStatus.InProgress, AcademyId = globalLanguages.Id, TeacherId = teacher2.Id },
                new Course { Name = "Gestión del tiempo y productividad", Description = "Planificación semanal, prioridades y hábitos para trabajar con foco.", Level = CourseLevel.Beginner, Price = 120, StartDate = new DateOnly(2027, 5, 3), EndDate = new DateOnly(2027, 6, 7), MaxStudents = 25, Status = CourseStatus.Draft, AcademyId = businessAcademy.Id },
                new Course { Name = "Fotografía digital para redes sociales", Description = "Composición, luz y edición básica para contenidos de redes sociales.", Level = CourseLevel.Beginner, Price = 180, StartDate = new DateOnly(2027, 5, 10), EndDate = new DateOnly(2027, 6, 14), MaxStudents = 20, Status = CourseStatus.Draft, AcademyId = digitalSkillsHub.Id }
            );

            context.SaveChanges();
        }

        // Cursos con fecha de presentacion y cursos de prueba relativos al arranque
        var ahora = DateTime.UtcNow;

        var techMastersDb = context.Academies.First(a => a.Name == "Tech Masters");
        var adeccoSchoolDb = context.Academies.First(a => a.Name == "Adecco School");
        var digitalSkillsHubDb = context.Academies.First(a => a.Name == "Digital Skills Hub");

        var fisicaCourse = new Course
        {
            Name = "Física Avanzada para la Universidad",
            Description = "Mecánica clásica, termodinámica y electromagnetismo para estudiantes de física.",
            Level = CourseLevel.Advanced,
            Price = 350,
            StartDate = new DateOnly(2026, 11, 2),
            EndDate = new DateOnly(2027, 3, 15),
            MaxStudents = 20,
            Status = CourseStatus.Open,
            AcademyId = techMastersDb.Id,
            TeacherId = teacher2.Id
        };
        var matesCourse = new Course
        {
            Name = "Matemáticas Avanzadas para la Universidad",
            Description = "Cálculo multivariable, ecuaciones diferenciales y álgebra lineal.",
            Level = CourseLevel.Advanced,
            Price = 330,
            StartDate = new DateOnly(2027, 2, 1),
            EndDate = new DateOnly(2027, 4, 30),
            MaxStudents = 18,
            Status = CourseStatus.Open,
            AcademyId = techMastersDb.Id,
            TeacherId = teacher2.Id
        };
        var cursoPrueba1 = new Course
        {
            Name = "Curso de prueba 1",
            Description = "Curso creado con fechas relativas al arranque (mes antes y mes después).",
            Level = CourseLevel.Beginner,
            Price = 100,
            StartDate = DateOnly.FromDateTime(ahora.AddMonths(-1)),
            EndDate = DateOnly.FromDateTime(ahora.AddMonths(1)),
            MaxStudents = 25,
            Status = CourseStatus.Open,
            AcademyId = adeccoSchoolDb.Id,
            TeacherId = teacher1.Id
        };
        var cursoPrueba2 = new Course
        {
            Name = "Curso de prueba 2",
            Description = "Curso creado con fechas relativas al arranque (mes después y dos meses después).",
            Level = CourseLevel.Beginner,
            Price = 100,
            StartDate = DateOnly.FromDateTime(ahora.AddMonths(1)),
            EndDate = DateOnly.FromDateTime(ahora.AddMonths(2)),
            MaxStudents = 25,
            Status = CourseStatus.Open,
            AcademyId = digitalSkillsHubDb.Id,
            TeacherId = teacher2.Id
        };

        context.Courses.AddRange(fisicaCourse, matesCourse, cursoPrueba1, cursoPrueba2);
        context.SaveChanges();

        // Cursos sobre los que se crean las lecciones, matrículas, notas y asistencias de demo.
        var excelCourse = context.Courses.First(c => c.Name == "Excel aplicado a recursos humanos");
        var sqlCourse = context.Courses.First(c => c.Name == "Fundamentos de SQL y bases de datos");
        var aspnetCourse = context.Courses.First(c => c.Name == "Introducción a ASP.NET Core MVC");
        var englishCourse = context.Courses.First(c => c.Name == "Inglés para el trabajo");
        var peopleCourse = context.Courses.First(c => c.Name == "Primeros pasos en la gestión de personas");
        var historyCourse = context.Courses.First(c => c.Name == "Historia de España en movimiento");
        var webCourse = context.Courses.First(c => c.Name == "Interfaces web con componentes modernos");
        var pythonCourse = context.Courses.First(c => c.Name == "Programación con Python desde cero");
        var networksCourse = context.Courses.First(c => c.Name == "Redes y administración de sistemas");
        var dotnetWebCourse = context.Courses.First(c => c.Name == "Desarrollo web con C# y .NET");
        var fisicaCourseDb = context.Courses.First(c => c.Name == "Física Avanzada para la Universidad");
        var matesCourseDb = context.Courses.First(c => c.Name == "Matemáticas Avanzadas para la Universidad");
        var cursoPrueba1Db = context.Courses.First(c => c.Name == "Curso de prueba 1");
        var cursoPrueba2Db = context.Courses.First(c => c.Name == "Curso de prueba 2");

        if (!context.Lessons.Any())
        {
            // Cada lección usa un aula de la misma academia que su curso. Dos lecciones futuras
            // no tienen aula todavía (ClassroomId es opcional), el resto sí.
            var primerAnio = context.Classrooms.First(c => c.Name == "Primer Año");
            var adeccoOnline = context.Classrooms.First(c => c.Name == "Adecco Online");
            var programacionWeb = context.Classrooms.First(c => c.Name == "Programación Web");
            var netAdvanced = context.Classrooms.First(c => c.Name == "NET Advanced");
            var angularLab = context.Classrooms.First(c => c.Name == "Angular Lab");
            var englishA1 = context.Classrooms.First(c => c.Name == "English A1");
            var historiaModerna = context.Classrooms.First(c => c.Name == "Historia Moderna");
            var aulaVirtualEso = context.Classrooms.First(c => c.Name == "Aula Virtual ESO");
            var aulaProgramacion = context.Classrooms.First(c => c.Name == "Aula de Programación");
            var laboratorioRedes = context.Classrooms.First(c => c.Name == "Laboratorio de Redes");
            var laboratorioSistemas = context.Classrooms.First(c => c.Name == "Laboratorio de Sistemas");

            // Zona horaria de España (UTC+1 en invierno) para convertir fechas fijas del 18/12 a UTC
            var tzSpain = TimeZoneInfo.FindSystemTimeZoneById("Romance Standard Time");
            var fechaLeccion18Local = new DateTime(2026, 12, 18, 19, 0, 0);
            var fechaLeccion18Utc = TimeZoneInfo.ConvertTimeToUtc(fechaLeccion18Local, tzSpain);
            var fechaLeccion19Local = new DateTime(2026, 12, 19, 15, 0, 0);
            var fechaLeccion19Utc = TimeZoneInfo.ConvertTimeToUtc(fechaLeccion19Local, tzSpain);

            context.Lessons.AddRange(
                // Programación con Python: fundamentos y práctica de resolución de problemas.
                new Lesson { Name = "Variables y tipos de datos", Description = "Declaración de variables y uso de tipos numéricos, texto y booleanos.", StartDate = new DateTime(2026, 11, 9, 18, 0, 0), EndDate = new DateTime(2026, 11, 9, 20, 0, 0), CourseId = pythonCourse.Id, ClassroomId = aulaProgramacion.Id },
                new Lesson { Name = "Condiciones y bucles", Description = "Control del flujo del programa con condicionales e iteraciones.", StartDate = new DateTime(2026, 11, 16, 18, 0, 0), EndDate = new DateTime(2026, 11, 16, 20, 0, 0), CourseId = pythonCourse.Id, ClassroomId = aulaProgramacion.Id },
                new Lesson { Name = "Funciones y módulos", Description = "Organización del código en funciones y módulos reutilizables.", StartDate = new DateTime(2026, 11, 23, 18, 0, 0), EndDate = new DateTime(2026, 11, 23, 20, 0, 0), CourseId = pythonCourse.Id, ClassroomId = aulaProgramacion.Id },

                // Redes y administración de sistemas.
                new Lesson { Name = "Direcciones IP y subredes", Description = "Direccionamiento IPv4 y división de redes en subredes.", StartDate = new DateTime(2027, 1, 13, 18, 0, 0), EndDate = new DateTime(2027, 1, 13, 20, 0, 0), CourseId = networksCourse.Id, ClassroomId = laboratorioRedes.Id },
                new Lesson { Name = "Enrutamiento y servicios de red", Description = "Principios de enrutamiento y configuración de servicios de red.", StartDate = new DateTime(2027, 1, 20, 18, 0, 0), EndDate = new DateTime(2027, 1, 20, 20, 0, 0), CourseId = networksCourse.Id, ClassroomId = laboratorioRedes.Id },
                new Lesson { Name = "Usuarios y permisos en Linux", Description = "Gestión de usuarios, grupos y permisos básicos del sistema.", StartDate = new DateTime(2027, 1, 27, 18, 0, 0), EndDate = new DateTime(2027, 1, 27, 20, 0, 0), CourseId = networksCourse.Id, ClassroomId = laboratorioSistemas.Id },

                // Desarrollo web con C# y .NET.
                new Lesson { Name = "Fundamentos de ASP.NET Core", Description = "Estructura de una aplicación web y ciclo de vida de una petición.", StartDate = new DateTime(2027, 3, 8, 18, 0, 0), EndDate = new DateTime(2027, 3, 8, 20, 0, 0), CourseId = dotnetWebCourse.Id, ClassroomId = laboratorioSistemas.Id },
                new Lesson { Name = "Rutas, controladores y vistas", Description = "Construcción de páginas web con controladores y vistas Razor.", StartDate = new DateTime(2027, 3, 15, 18, 0, 0), EndDate = new DateTime(2027, 3, 15, 20, 0, 0), CourseId = dotnetWebCourse.Id, ClassroomId = laboratorioSistemas.Id },
                new Lesson { Name = "Acceso a datos con Entity Framework Core", Description = "Persistencia de datos y consultas con Entity Framework Core.", StartDate = new DateTime(2027, 3, 22, 18, 0, 0), EndDate = new DateTime(2027, 3, 22, 20, 0, 0), CourseId = dotnetWebCourse.Id, ClassroomId = laboratorioSistemas.Id },

                // Excel aplicado a recursos humanos: curso finalizado, lunes de 18:00 a 20:00.
                new Lesson { Name = "Fórmulas y funciones básicas", Description = "Sumas, promedios y funciones condicionales aplicadas a plantillas.", StartDate = new DateTime(2026, 9, 14, 18, 0, 0), EndDate = new DateTime(2026, 9, 14, 20, 0, 0), CourseId = excelCourse.Id, ClassroomId = primerAnio.Id },
                new Lesson { Name = "Tablas dinámicas", Description = "Resumen de ausencias y costes por departamento.", StartDate = new DateTime(2026, 9, 21, 18, 0, 0), EndDate = new DateTime(2026, 9, 21, 20, 0, 0), CourseId = excelCourse.Id, ClassroomId = primerAnio.Id },
                new Lesson { Name = "Gráficos para informes", Description = "Gráficos claros para presentar datos de personal.", StartDate = new DateTime(2026, 9, 28, 18, 0, 0), EndDate = new DateTime(2026, 9, 28, 20, 0, 0), CourseId = excelCourse.Id, ClassroomId = primerAnio.Id },
                new Lesson { Name = "Caso práctico: cálculo de nóminas", Description = "Ejercicio final con una plantilla de ejemplo.", StartDate = new DateTime(2026, 10, 5, 18, 0, 0), EndDate = new DateTime(2026, 10, 5, 20, 0, 0), CourseId = excelCourse.Id, ClassroomId = primerAnio.Id },

                // Fundamentos de SQL: curso finalizado, martes de 18:00 a 20:00.
                new Lesson { Name = "Modelo relacional", Description = "Tablas, claves primarias y claves foráneas.", StartDate = new DateTime(2026, 9, 22, 18, 0, 0), EndDate = new DateTime(2026, 9, 22, 20, 0, 0), CourseId = sqlCourse.Id, ClassroomId = programacionWeb.Id },
                new Lesson { Name = "Consultas SELECT y JOIN", Description = "Filtros, ordenación y unión de tablas.", StartDate = new DateTime(2026, 10, 6, 18, 0, 0), EndDate = new DateTime(2026, 10, 6, 20, 0, 0), CourseId = sqlCourse.Id, ClassroomId = programacionWeb.Id },
                new Lesson { Name = "Diseño de una base de datos", Description = "Del enunciado al esquema de tablas.", StartDate = new DateTime(2026, 10, 20, 18, 0, 0), EndDate = new DateTime(2026, 10, 20, 20, 0, 0), CourseId = sqlCourse.Id, ClassroomId = programacionWeb.Id },

                // Introducción a ASP.NET Core MVC: curso en marcha, miércoles de 18:00 a 20:30.
                new Lesson { Name = "Controladores y rutas", Description = "Cómo llega una petición a una acción del controlador.", StartDate = new DateTime(2026, 10, 14, 18, 0, 0), EndDate = new DateTime(2026, 10, 14, 20, 30, 0), CourseId = aspnetCourse.Id, ClassroomId = netAdvanced.Id },
                new Lesson { Name = "Vistas Razor", Description = "Vistas tipadas, layouts y helpers de etiquetas.", StartDate = new DateTime(2026, 10, 21, 18, 0, 0), EndDate = new DateTime(2026, 10, 21, 20, 30, 0), CourseId = aspnetCourse.Id, ClassroomId = netAdvanced.Id },
                new Lesson { Name = "Entity Framework Core", Description = "DbContext, entidades y consultas con LINQ.", StartDate = new DateTime(2026, 10, 28, 18, 0, 0), EndDate = new DateTime(2026, 10, 28, 20, 30, 0), CourseId = aspnetCourse.Id, ClassroomId = netAdvanced.Id },
                new Lesson { Name = "Relaciones y claves foráneas", Description = "Asociaciones 1:N y comportamiento al borrar.", StartDate = new DateTime(2026, 11, 4, 18, 0, 0), EndDate = new DateTime(2026, 11, 4, 20, 30, 0), CourseId = aspnetCourse.Id, ClassroomId = netAdvanced.Id },
                new Lesson { Name = "Formularios y validación", Description = "Crear y editar entidades con validación en servidor.", StartDate = new DateTime(2026, 11, 11, 18, 0, 0), EndDate = new DateTime(2026, 11, 11, 20, 30, 0), CourseId = aspnetCourse.Id, ClassroomId = netAdvanced.Id },
                new Lesson { Name = "Identity y roles", Description = "Login, cuentas de usuario y permisos por rol.", StartDate = new DateTime(2026, 11, 18, 18, 0, 0), EndDate = new DateTime(2026, 11, 18, 20, 30, 0), CourseId = aspnetCourse.Id },

                // Inglés para el trabajo: curso en marcha, jueves de 16:00 a 17:30.
                new Lesson { Name = "Presentaciones profesionales", Description = "Cómo presentarse y presentar un proyecto en inglés.", StartDate = new DateTime(2026, 10, 15, 16, 0, 0), EndDate = new DateTime(2026, 10, 15, 17, 30, 0), CourseId = englishCourse.Id, ClassroomId = englishA1.Id },
                new Lesson { Name = "Reuniones y llamadas", Description = "Vocabulario y frases útiles para reuniones.", StartDate = new DateTime(2026, 10, 22, 16, 0, 0), EndDate = new DateTime(2026, 10, 22, 17, 30, 0), CourseId = englishCourse.Id, ClassroomId = englishA1.Id },
                new Lesson { Name = "Correos profesionales", Description = "Estructura y tono de un correo de trabajo.", StartDate = new DateTime(2026, 10, 29, 16, 0, 0), EndDate = new DateTime(2026, 10, 29, 17, 30, 0), CourseId = englishCourse.Id, ClassroomId = englishA1.Id },
                new Lesson { Name = "Entrevistas de trabajo", Description = "Preguntas habituales y cómo responderlas.", StartDate = new DateTime(2026, 11, 12, 16, 0, 0), EndDate = new DateTime(2026, 11, 12, 17, 30, 0), CourseId = englishCourse.Id, ClassroomId = englishA1.Id },

                // Primeros pasos en la gestión de personas: acaba de empezar (martes y jueves, 18:00 a 20:00).
                new Lesson { Name = "Introducción a la gestión de personas", Description = "Qué hace un departamento de recursos humanos.", StartDate = new DateTime(2026, 11, 3, 18, 0, 0), EndDate = new DateTime(2026, 11, 3, 20, 0, 0), CourseId = peopleCourse.Id, ClassroomId = primerAnio.Id },
                new Lesson { Name = "Selección y acogida", Description = "Cómo se incorpora a una persona nueva al equipo.", StartDate = new DateTime(2026, 11, 5, 18, 0, 0), EndDate = new DateTime(2026, 11, 5, 20, 0, 0), CourseId = peopleCourse.Id, ClassroomId = adeccoOnline.Id },
                new Lesson { Name = "Desarrollo profesional", Description = "Planes de formación y carrera.", StartDate = new DateTime(2026, 11, 10, 18, 0, 0), EndDate = new DateTime(2026, 11, 10, 20, 0, 0), CourseId = peopleCourse.Id, ClassroomId = primerAnio.Id },
                new Lesson { Name = "Evaluación del desempeño", Description = "Objetivos, indicadores y conversaciones de seguimiento.", StartDate = new DateTime(2026, 11, 12, 18, 0, 0), EndDate = new DateTime(2026, 11, 12, 20, 0, 0), CourseId = peopleCourse.Id },

                // Historia de España en movimiento: acaba de empezar (jueves de 10:00 a 12:00).
                new Lesson { Name = "España a comienzos del siglo XX", Description = "Cambios sociales y políticos de principios de siglo.", StartDate = new DateTime(2026, 11, 5, 10, 0, 0), EndDate = new DateTime(2026, 11, 5, 12, 0, 0), CourseId = historyCourse.Id, ClassroomId = historiaModerna.Id },
                new Lesson { Name = "La Segunda República", Description = "Reformas y debates de la década de 1930.", StartDate = new DateTime(2026, 11, 12, 10, 0, 0), EndDate = new DateTime(2026, 11, 12, 12, 0, 0), CourseId = historyCourse.Id, ClassroomId = historiaModerna.Id },
                new Lesson { Name = "La Transición", Description = "El paso a la democracia y la Constitución de 1978.", StartDate = new DateTime(2026, 11, 19, 10, 0, 0), EndDate = new DateTime(2026, 11, 19, 12, 0, 0), CourseId = historyCourse.Id, ClassroomId = aulaVirtualEso.Id },

                // Interfaces web con componentes modernos: empieza la semana que viene (martes de 10:00 a 12:00).
                new Lesson { Name = "Componentes y plantillas", Description = "Qué es un componente y cómo se reutiliza.", StartDate = new DateTime(2026, 11, 10, 10, 0, 0), EndDate = new DateTime(2026, 11, 10, 12, 0, 0), CourseId = webCourse.Id, ClassroomId = angularLab.Id },
                new Lesson { Name = "Estado y eventos", Description = "Cómo reacciona un componente a las acciones del usuario.", StartDate = new DateTime(2026, 11, 17, 10, 0, 0), EndDate = new DateTime(2026, 11, 17, 12, 0, 0), CourseId = webCourse.Id, ClassroomId = angularLab.Id },
                new Lesson { Name = "Mecánica Clásica", Description = "Leyes de Newton, movimiento y fuerzas.", StartDate = fechaLeccion18Utc, EndDate = fechaLeccion18Utc.AddHours(2), CourseId = fisicaCourseDb.Id, ClassroomId = netAdvanced.Id },
                new Lesson { Name = "Cálculo Multivariable", Description = "Integrales dobles, triples y campos vectores.", StartDate = fechaLeccion19Utc, EndDate = fechaLeccion19Utc.AddHours(2), CourseId = matesCourseDb.Id, ClassroomId = angularLab.Id },
                new Lesson { Name = "Lección de prueba 1", Description = "Lección creada 3 horas después del arranque del servidor.", StartDate = ahora.AddHours(3), EndDate = ahora.AddHours(5), CourseId = cursoPrueba1Db.Id }
            );

            context.SaveChanges();
        }

        if (!context.Enrollments.Any())
        {
            // 15 matrículas: ningún alumno repite curso. Hay matrículas completadas, activas,
            // pendientes de pago y una abandonada, para ver todos los estados.
            context.Enrollments.AddRange(
                new Enrollment { StudentId = student1.Id, CourseId = excelCourse.Id, EnrolledAt = new DateTime(2026, 9, 1, 10, 0, 0), IsPaid = true, Status = EnrollmentStatus.Active },
                new Enrollment { StudentId = student2.Id, CourseId = excelCourse.Id, EnrolledAt = new DateTime(2026, 9, 3, 12, 30, 0), IsPaid = true, Status = EnrollmentStatus.Active },
                new Enrollment { StudentId = student3.Id, CourseId = excelCourse.Id, EnrolledAt = new DateTime(2026, 9, 5, 9, 15, 0), IsPaid = true, Status = EnrollmentStatus.Active },

                new Enrollment { StudentId = student1.Id, CourseId = sqlCourse.Id, EnrolledAt = new DateTime(2026, 9, 8, 11, 0, 0), IsPaid = true, Status = EnrollmentStatus.Completed },
                new Enrollment { StudentId = student3.Id, CourseId = sqlCourse.Id, EnrolledAt = new DateTime(2026, 9, 10, 16, 45, 0), IsPaid = true, Status = EnrollmentStatus.Completed },

                new Enrollment { StudentId = student1.Id, CourseId = aspnetCourse.Id, EnrolledAt = new DateTime(2026, 9, 28, 10, 20, 0), IsPaid = true, Status = EnrollmentStatus.Active },
                new Enrollment { StudentId = student2.Id, CourseId = aspnetCourse.Id, EnrolledAt = new DateTime(2026, 9, 30, 18, 5, 0), IsPaid = true, Status = EnrollmentStatus.Active },
                new Enrollment { StudentId = student3.Id, CourseId = aspnetCourse.Id, EnrolledAt = new DateTime(2026, 10, 5, 9, 40, 0), IsPaid = true, Status = EnrollmentStatus.Active },

                new Enrollment { StudentId = student2.Id, CourseId = englishCourse.Id, EnrolledAt = new DateTime(2026, 10, 5, 13, 0, 0), IsPaid = true, Status = EnrollmentStatus.Active },
                new Enrollment { StudentId = student3.Id, CourseId = englishCourse.Id, EnrolledAt = new DateTime(2026, 10, 8, 17, 30, 0), IsPaid = true, Status = EnrollmentStatus.Active },

                new Enrollment { StudentId = student1.Id, CourseId = peopleCourse.Id, EnrolledAt = new DateTime(2026, 10, 20, 10, 0, 0), IsPaid = true, Status = EnrollmentStatus.Active },
                new Enrollment { StudentId = student2.Id, CourseId = peopleCourse.Id, EnrolledAt = new DateTime(2026, 11, 2, 19, 10, 0), IsPaid = false, Status = EnrollmentStatus.Pending },

                new Enrollment { StudentId = student1.Id, CourseId = historyCourse.Id, EnrolledAt = new DateTime(2026, 10, 28, 12, 0, 0), IsPaid = true, Status = EnrollmentStatus.Active },
                new Enrollment { StudentId = student3.Id, CourseId = historyCourse.Id, EnrolledAt = new DateTime(2026, 11, 4, 8, 30, 0), IsPaid = false, Status = EnrollmentStatus.Pending },

                new Enrollment { StudentId = student2.Id, CourseId = webCourse.Id, EnrolledAt = new DateTime(2026, 11, 4, 20, 0, 0), IsPaid = false, Status = EnrollmentStatus.Pending }
            );

            // Matrículas de los 3 alumnos al curso de Física Avanzada (para ver los exámenes)
            var fisicaCourseForEnrollment = context.Courses.First(c => c.Name == "Física Avanzada para la Universidad");
            context.Enrollments.AddRange(
                new Enrollment { StudentId = student1.Id, CourseId = fisicaCourseForEnrollment.Id, EnrolledAt = new DateTime(2026, 11, 1, 10, 0, 0), IsPaid = true, Status = EnrollmentStatus.Active },
                new Enrollment { StudentId = student2.Id, CourseId = fisicaCourseForEnrollment.Id, EnrolledAt = new DateTime(2026, 11, 2, 12, 0, 0), IsPaid = true, Status = EnrollmentStatus.Active },
                new Enrollment { StudentId = student3.Id, CourseId = fisicaCourseForEnrollment.Id, EnrolledAt = new DateTime(2026, 11, 3, 9, 0, 0), IsPaid = true, Status = EnrollmentStatus.Active }
            );

            // Matrículas de los 3 alumnos al Curso de prueba 1 (para ver el examen de prueba)
            var cursoPrueba1ForEnrollment = context.Courses.First(c => c.Name == "Curso de prueba 1");
            context.Enrollments.AddRange(
                new Enrollment { StudentId = student1.Id, CourseId = cursoPrueba1ForEnrollment.Id, EnrolledAt = new DateTime(2026, 11, 1, 11, 0, 0), IsPaid = true, Status = EnrollmentStatus.Active },
                new Enrollment { StudentId = student2.Id, CourseId = cursoPrueba1ForEnrollment.Id, EnrolledAt = new DateTime(2026, 11, 2, 13, 0, 0), IsPaid = true, Status = EnrollmentStatus.Active },
                new Enrollment { StudentId = student3.Id, CourseId = cursoPrueba1ForEnrollment.Id, EnrolledAt = new DateTime(2026, 11, 3, 10, 0, 0), IsPaid = true, Status = EnrollmentStatus.Active }
            );

            context.SaveChanges();
        }

        if (!context.Grades.Any())
        {
            // Notas solo de matrículas con curso avanzado o terminado. Algunas sin comentario (es opcional).
            context.Grades.AddRange(
                // Excel aplicado a recursos humanos (finalizado)
                new Grade { EnrollmentId = FindEnrollment(context, student1, excelCourse).Id, Value = 8.5, GradeType = GradeType.Exam, GradedAt = new DateTime(2026, 9, 29), Comments = "Buen dominio de las fórmulas.", ImageFileName = "placeholder1.jpg" },
                new Grade { EnrollmentId = FindEnrollment(context, student1, excelCourse).Id, Value = 9.0, GradeType = GradeType.Final, GradedAt = new DateTime(2026, 10, 8), Comments = "Excelente trabajo final.", ImageFileName = "placeholder2.jpg" },
                new Grade { EnrollmentId = FindEnrollment(context, student2, excelCourse).Id, Value = 7.0, GradeType = GradeType.Assignment, GradedAt = new DateTime(2026, 9, 28), ImageFileName = "placeholder3.jpg" },
                new Grade { EnrollmentId = FindEnrollment(context, student2, excelCourse).Id, Value = 7.5, GradeType = GradeType.Final, GradedAt = new DateTime(2026, 10, 8), Comments = "Aprobado con buena evolución.", ImageFileName = "placeholder1.jpg" },
                new Grade { EnrollmentId = FindEnrollment(context, student3, excelCourse).Id, Value = 3.5, GradeType = GradeType.Assignment, GradedAt = new DateTime(2026, 9, 22), Comments = "Entrega incompleta.", ImageFileName = "placeholder4.jpg" },

                // Fundamentos de SQL (finalizado)
                new Grade { EnrollmentId = FindEnrollment(context, student1, sqlCourse).Id, Value = 9.5, GradeType = GradeType.Exam, GradedAt = new DateTime(2026, 10, 6), Comments = "Consultas muy bien resueltas.", ImageFileName = "placeholder3.jpg" },
                new Grade { EnrollmentId = FindEnrollment(context, student1, sqlCourse).Id, Value = 9.2, GradeType = GradeType.Final, GradedAt = new DateTime(2026, 10, 21), ImageFileName = "placeholder1.jpg" },
                new Grade { EnrollmentId = FindEnrollment(context, student3, sqlCourse).Id, Value = 6.0, GradeType = GradeType.Exam, GradedAt = new DateTime(2026, 10, 6), Comments = "Repasar los JOIN.", ImageFileName = "placeholder2.jpg" },
                new Grade { EnrollmentId = FindEnrollment(context, student3, sqlCourse).Id, Value = 6.5, GradeType = GradeType.Final, GradedAt = new DateTime(2026, 10, 21), ImageFileName = "placeholder1.jpg" },

                // Introducción a ASP.NET Core MVC (en marcha)
                new Grade { EnrollmentId = FindEnrollment(context, student1, aspnetCourse).Id, Value = 8.0, GradeType = GradeType.Assignment, GradedAt = new DateTime(2026, 10, 22), Comments = "Controlador y vistas correctos.", ImageFileName = "placeholder3.jpg" },
                new Grade { EnrollmentId = FindEnrollment(context, student1, aspnetCourse).Id, Value = 7.5, GradeType = GradeType.Exam, GradedAt = new DateTime(2026, 11, 4), ImageFileName = "placeholder1.jpg" },
                new Grade { EnrollmentId = FindEnrollment(context, student2, aspnetCourse).Id, Value = 9.5, GradeType = GradeType.Assignment, GradedAt = new DateTime(2026, 10, 22), Comments = "Entrega muy cuidada.", ImageFileName = "placeholder3.jpg" },
                new Grade { EnrollmentId = FindEnrollment(context, student3, aspnetCourse).Id, Value = 4.5, GradeType = GradeType.Assignment, GradedAt = new DateTime(2026, 10, 29), Comments = "Faltan validaciones; hay que repetirla.", ImageFileName = "placeholder2.jpg" },

                // Inglés para el trabajo (en marcha)
                new Grade { EnrollmentId = FindEnrollment(context, student2, englishCourse).Id, Value = 7.8, GradeType = GradeType.Assignment, GradedAt = new DateTime(2026, 10, 30), ImageFileName = "placeholder4.jpg" },
                new Grade { EnrollmentId = FindEnrollment(context, student3, englishCourse).Id, Value = 5.0, GradeType = GradeType.Exam, GradedAt = new DateTime(2026, 10, 30), Comments = "Aprobado justo; reforzar el vocabulario.", ImageFileName = "placeholder1.jpg" }
            );

            context.SaveChanges();
        }



        // Exámenes demo para el profesor "teacher"
        if (!context.Exams.Any())
        {
            var exam1 = new Exam
            {
                Title = "Examen de Gestión de Personas",
                Description = "Examen sobre gestión de personas, selección, acogida y desarrollo profesional.",
                CourseId = peopleCourse.Id,
                TeacherId = teacher2.Id,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                ImageFileName = "placeholder1.jpg"
            };
            var exam2 = new Exam
            {
                Title = "Examen de Historia de España",
                Description = "Examen sobre historia de España desde la antigüedad hasta la actualidad.",
                CourseId = historyCourse.Id,
                TeacherId = teacher2.Id,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                ImageFileName = "placeholder2.jpg"
            };

            context.Exams.AddRange(exam1, exam2);
            context.SaveChanges();

            // Examen para fecha de presentacion (fechas fijas del 18/12, hora España a UTC)
            var ahoraExams = DateTime.UtcNow;
            var tzSpainExams = TimeZoneInfo.FindSystemTimeZoneById("Romance Standard Time");
            var fechaAperturaExamenLocal = new DateTime(2026, 12, 18, 1, 0, 0);
            var fechaAperturaExamenUtc = TimeZoneInfo.ConvertTimeToUtc(fechaAperturaExamenLocal, tzSpainExams);
            var fechaCierreExamenLocal = new DateTime(2026, 12, 19, 23, 59, 59);
            var fechaCierreExamenUtc = TimeZoneInfo.ConvertTimeToUtc(fechaCierreExamenLocal, tzSpainExams);

            var examenFisica = new Exam
            {
                Title = "Mecánica Cuántica - Examen",
                Description = "Examen teórico de mecánica cuántica.",
                CourseId = fisicaCourseDb.Id,
                TeacherId = teacher2.Id,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                FechaApertura = ahoraExams.AddHours(-3),
                FechaCierre = ahoraExams.AddHours(3),
                MaxIntentos = 3,
                ImageFileName = "placeholder3.jpg"
            };

            // Examen de prueba (fechas relativas al arranque: 3h antes y 3h después)
            var examenPrueba = new Exam
            {
                Title = "Examen de prueba 1",
                Description = "Examen creado con fechas relativas al arranque (3h antes y 3h después).",
                CourseId = cursoPrueba1Db.Id,
                TeacherId = teacher1.Id,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                FechaApertura = ahoraExams.AddHours(-3),
                FechaCierre = ahoraExams.AddHours(3),
                MaxIntentos = 3,
                ImageFileName = "placeholder4.jpg"
            };

            context.Exams.AddRange(examenFisica, examenPrueba);
            context.SaveChanges();

            // Preguntas del examen tipo test
            context.Questions.AddRange(
                new Question
                {
                    Text = "¿Cuál es la ecuación de Schrödinger dependiente del tiempo para una partícula sin espín en un potencial V(x)?",
                    Option1 = "iℏ ∂ψ/∂t = -ℏ²/2m ∇²ψ + V(x)ψ",
                    Option2 = "∂²ψ/∂x² + (2m/ℏ²)(E - V)ψ = 0",
                    Option3 = "Δx Δp ≥ ℏ/2",
                    Option4 = "H|ψ⟩ = E|ψ⟩",
                    CorrectOption = 1,
                    ExamId = examenFisica.Id
                },
                new Question
                {
                    Text = "¿Qué relación se cumple entre la incertidumbre en posición (Δx) y momento (Δp) según el principio de incertidumbre de Heisenberg?",
                    Option1 = "Δx + Δp ≥ h",
                    Option2 = "Δx Δp ≤ ℏ/2",
                    Option3 = "Δx Δp = ℏ",
                    Option4 = "Δx Δp ≥ ℏ/2",
                    CorrectOption = 4,
                    ExamId = examenFisica.Id
                },
                new Question
                {
                    Text = "¿Qué matrices representan el operador de espín para una partícula de espín 1/2?",
                    Option1 = "Matrices de Gell-Mann",
                    Option2 = "Matrices de Pauli",
                    Option3 = "Matrices de Dirac",
                    Option4 = "Matrices de Hamilton",
                    CorrectOption = 2,
                    ExamId = examenFisica.Id
                }
            );

            // Preguntas del examen de prueba 1
            context.Questions.AddRange(
                new Question
                {
                    Text = "¿Cuál es la capital de Francia?",
                    Option1 = "Londres",
                    Option2 = "París",
                    Option3 = "Berlín",
                    Option4 = "Roma",
                    CorrectOption = 2,
                    ExamId = examenPrueba.Id
                },
                new Question
                {
                    Text = "¿Cuánto es 2 + 2?",
                    Option1 = "3",
                    Option2 = "4",
                    Option3 = "5",
                    Option4 = "6",
                    CorrectOption = 2,
                    ExamId = examenPrueba.Id
                },
                new Question
                {
                    Text = "¿Quién escribió 'Cien años de soledad'?",
                    Option1 = "Gabriel García Márquez",
                    Option2 = "Mario Vargas Llosa",
                    Option3 = "Julio Cortázar",
                    Option4 = "Jorge Luis Borges",
                    CorrectOption = 1,
                    ExamId = examenPrueba.Id
                }
            );

            context.SaveChanges();

            context.Questions.AddRange(
                // Preguntas del examen 1
                new Question
                {
                    Text = "¿Cuál es el objetivo principal de un proceso de selección de personal?",
                    Option1 = "Contratar al candidato más barato",
                    Option2 = "Encontrar al candidato más adecuado para el puesto y la empresa",
                    Option3 = "Cubrir la vacante lo más rápido posible",
                    Option4 = "Reducir el número de empleados",
                    CorrectOption = 2,
                    ExamId = exam1.Id
                },
                new Question
                {
                    Text = "¿Qué es la acogida (onboarding) de un nuevo empleado?",
                    Option1 = "Entregar el contrato de trabajo",
                    Option2 = "El proceso de integración del nuevo empleado en la empresa y su puesto",
                    Option3 = "Realizar la entrevista final",
                    Option4 = "Darle el alta en la seguridad social",
                    CorrectOption = 2,
                    ExamId = exam1.Id
                },
                new Question
                {
                    Text = "¿Qué es un plan de desarrollo profesional?",
                    Option1 = "Un calendario de vacaciones",
                    Option2 = "Un documento que define los objetivos de carrera y formación de un empleado",
                    Option3 = "Una lista de sanciones disciplinarias",
                    Option4 = "Un cálculo de nómina",
                    CorrectOption = 2,
                    ExamId = exam1.Id
                },
                        // Preguntas del examen 2
                new Question
                {
                    Text = "¿En qué año comenzó la Guerra Civil Española?",
                    Option1 = "1931",
                    Option2 = "1936",
                    Option3 = "1939",
                    Option4 = "1945",
                    CorrectOption = 2,
                    ExamId = exam2.Id
                },
                new Question
                {
                    Text = "¿Quién fue el primer rey de la dinastía borbónica en España?",
                    Option1 = "Carlos I",
                    Option2 = "Felipe V",
                    Option3 = "Fernando VI",
                    Option4 = "Carlos III",
                    CorrectOption = 2,
                    ExamId = exam2.Id
                },
                new Question
                {
                    Text = "¿Qué evento marcó el inicio de la Reconquista?",
                    Option1 = "La batalla de Covadonga",
                    Option2 = "La toma de Granada",
                    Option3 = "La batalla de las Navas de Tolosa",
                    Option4 = "La conquista de Toledo",
                    CorrectOption = 1,
                    ExamId = exam2.Id
                }
            );

            context.SaveChanges();
        }

                // Exámenes ya cerrados para demostración de la zona de revisión del profesor
        if (!context.Exams.Any(e => e.Title.Contains("Examen Final"))) 
        {
            var examClosed1 = new Exam
            {
                Title = "Examen Final de ASP.NET Core MVC",
                Description = "Examen final del primer trimestre de ASP.NET Core MVC.",
                CourseId = aspnetCourse.Id,
                TeacherId = teacher2.Id,
                IsActive = false,
                CreatedAt = new DateTime(2026, 9, 1, 8, 0, 0),
                FechaApertura = new DateTime(2026, 10, 1, 8, 0, 0),
                FechaCierre = new DateTime(2026, 10, 20, 23, 59, 59),
                MaxIntentos = 3,
                ImageFileName = "placeholder3.jpg"
            };
            var examClosed2 = new Exam
            {
                Title = "Examen Final de Historia",
                Description = "Examen final del primer trimestre de historia.",
                CourseId = historyCourse.Id,
                TeacherId = teacher2.Id,
                IsActive = false,
                CreatedAt = new DateTime(2026, 9, 1, 8, 0, 0),
                FechaApertura = new DateTime(2026, 10, 5, 8, 0, 0),
                FechaCierre = new DateTime(2026, 10, 30, 23, 59, 59),
                MaxIntentos = 3,
                ImageFileName = "placeholder4.jpg"
            };

            context.Exams.AddRange(examClosed1, examClosed2);
            context.SaveChanges();

            // Preguntas del examen 1 (ASP.NET Core MVC)
            context.Questions.AddRange(
                new Question
                {
                    Text = "¿Qué atributo se usa para definir una acción que responde a peticiones HTTP GET en ASP.NET Core MVC?",
                    Option1 = "[HttpPost]",
                    Option2 = "[HttpGet]",
                    Option3 = "[HttpPut]",
                    Option4 = "[HttpDelete]",
                    CorrectOption = 2,
                    ExamId = examClosed1.Id
                },
                new Question
                {
                    Text = "¿Qué es un ViewModel en ASP.NET Core MVC?",
                    Option1 = "Una clase que representa datos para la vista",
                    Option2 = "Una clase que representa la base de datos",
                    Option3 = "Una clase que representa el controlador",
                    Option4 = "Una clase que representa la ruta",
                    CorrectOption = 1,
                    ExamId = examClosed1.Id
                },
                new Question
                {
                    Text = "¿Qué middleware permite el uso de controladores y vistas en ASP.NET Core MVC?",
                    Option1 = "app.UseAuthentication()",
                    Option2 = "app.UseAuthorization()",
                    Option3 = "app.MapControllers()",
                    Option4 = "app.MapRazorPages()",
                    CorrectOption = 3,
                    ExamId = examClosed1.Id
                });

            // Preguntas del examen 2 (Historia)
            context.Questions.AddRange(
                new Question
                {
                    Text = "¿En qué año cayó el Imperio Romano de Occidente?",
                    Option1 = "410 d.C.",
                    Option2 = "476 d.C.",
                    Option3 = "500 d.C.",
                    Option4 = "527 d.C.",
                    CorrectOption = 2,
                    ExamId = examClosed2.Id
                },
                new Question
                {
                    Text = "¿Quién fue el primer emperador de Roma?",
                    Option1 = "Julio César",
                    Option2 = "Augusto",
                    Option3 = "Nerón",
                    Option4 = "Trajano",
                    CorrectOption = 2,
                    ExamId = examClosed2.Id
                },
                new Question
                {
                    Text = "¿En qué año comenzó la Primera Guerra Mundial?",
                    Option1 = "1914",
                    Option2 = "1916",
                    Option3 = "1918",
                    Option4 = "1920",
                    CorrectOption = 1,
                    ExamId = examClosed2.Id
                });

            context.SaveChanges();

            // Intentos del examen 1 - Estudiante 1 (dos intentos)
            var exam1Attempt1 = new ExamAttempt
            {
                ExamId = examClosed1.Id,
                StudentId = student1.Id,
                StartedAt = new DateTime(2026, 10, 15, 10, 0, 0),
                CompletedAt = new DateTime(2026, 10, 15, 10, 25, 0),
                Score = 6.67,
                Validado = false,
                IsCompleted = true
            };
            context.ExamAttempts.Add(exam1Attempt1);
            context.SaveChanges();

            context.ExamAnswers.AddRange(
                new ExamAnswer
                {
                    ExamAttemptId = exam1Attempt1.Id,
                    QuestionId = context.Questions.First(q => q.ExamId == examClosed1.Id && q.Text == "¿Qué atributo se usa para definir una acción que responde a peticiones HTTP GET en ASP.NET Core MVC?").Id,
                    SelectedOption = 2,
                    IsCorrect = true,
                    ComentarioAlumno = null
                },
                new ExamAnswer
                {
                    ExamAttemptId = exam1Attempt1.Id,
                    QuestionId = context.Questions.First(q => q.ExamId == examClosed1.Id && q.Text == "¿Qué es un ViewModel en ASP.NET Core MVC?").Id,
                    SelectedOption = 1,
                    IsCorrect = true,
                    ComentarioAlumno = null
                },
                new ExamAnswer
                {
                    ExamAttemptId = exam1Attempt1.Id,
                    QuestionId = context.Questions.First(q => q.ExamId == examClosed1.Id && q.Text == "¿Qué middleware permite el uso de controladores y vistas en ASP.NET Core MVC?").Id,
                    SelectedOption = 4,
                    IsCorrect = false,
                    ComentarioAlumno = "Confundí la configuración MVC con Razor Pages."
                }
            );

            var exam1Attempt2 = new ExamAttempt
            {
                ExamId = examClosed1.Id,
                StudentId = student2.Id,
                StartedAt = new DateTime(2026, 10, 18, 15, 0, 0),
                CompletedAt = new DateTime(2026, 10, 21, 10, 30, 0),
                Score = 3.33,
                Validado = false,
                IsCompleted = true
            };
            context.ExamAttempts.Add(exam1Attempt2);
            context.SaveChanges();

            context.ExamAnswers.AddRange(
                new ExamAnswer
                {
                    ExamAttemptId = exam1Attempt2.Id,
                    QuestionId = context.Questions.First(q => q.ExamId == examClosed1.Id && q.Text == "¿Qué atributo se usa para definir una acción que responde a peticiones HTTP GET en ASP.NET Core MVC?").Id,
                    SelectedOption = 1,
                    IsCorrect = false,
                    ComentarioAlumno = null
                },
                new ExamAnswer
                {
                    ExamAttemptId = exam1Attempt2.Id,
                    QuestionId = context.Questions.First(q => q.ExamId == examClosed1.Id && q.Text == "¿Qué es un ViewModel en ASP.NET Core MVC?").Id,
                    SelectedOption = 1,
                    IsCorrect = true,
                    ComentarioAlumno = null
                },
                new ExamAnswer
                {
                    ExamAttemptId = exam1Attempt2.Id,
                    QuestionId = context.Questions.First(q => q.ExamId == examClosed1.Id && q.Text == "¿Qué middleware permite el uso de controladores y vistas en ASP.NET Core MVC?").Id,
                    SelectedOption = 2,
                    IsCorrect = false,
                    ComentarioAlumno = null
                }
            );

            // Intento del examen 1 - Estudiante 3 (un intento, validado)
            var exam1Attempt3 = new ExamAttempt
            {
                ExamId = examClosed1.Id,
                StudentId = student3.Id,
                StartedAt = new DateTime(2026, 10, 19, 14, 0, 0),
                CompletedAt = new DateTime(2026, 10, 19, 14, 15, 0),
                Score = 10.0,
                Validado = false,
                IsCompleted = true
            };
            context.ExamAttempts.Add(exam1Attempt3);
            context.SaveChanges();

            context.ExamAnswers.AddRange(
                new ExamAnswer
                {
                    ExamAttemptId = exam1Attempt3.Id,
                    QuestionId = context.Questions.First(q => q.ExamId == examClosed1.Id && q.Text == "¿Qué atributo se usa para definir una acción que responde a peticiones HTTP GET en ASP.NET Core MVC?").Id,
                    SelectedOption = 2,
                    IsCorrect = true,
                    ComentarioAlumno = null
                },
                new ExamAnswer
                {
                    ExamAttemptId = exam1Attempt3.Id,
                    QuestionId = context.Questions.First(q => q.ExamId == examClosed1.Id && q.Text == "¿Qué es un ViewModel en ASP.NET Core MVC?").Id,
                    SelectedOption = 1,
                    IsCorrect = true,
                    ComentarioAlumno = null
                },
                new ExamAnswer
                {
                    ExamAttemptId = exam1Attempt3.Id,
                    QuestionId = context.Questions.First(q => q.ExamId == examClosed1.Id && q.Text == "¿Qué middleware permite el uso de controladores y vistas en ASP.NET Core MVC?").Id,
                    SelectedOption = 3,
                    IsCorrect = true,
                    ComentarioAlumno = null
                }
            );

            // Intentos del examen 2 - Estudiante 1 y 3
            var exam2Attempt1 = new ExamAttempt
            {
                ExamId = examClosed2.Id,
                StudentId = student1.Id,
                StartedAt = new DateTime(2026, 10, 15, 10, 0, 0),
                CompletedAt = new DateTime(2026, 10, 15, 10, 25, 0),
                Score = 3.33,
                Validado = false,
                IsCompleted = true
            };
            context.ExamAttempts.Add(exam2Attempt1);
            context.SaveChanges();

            context.ExamAnswers.AddRange(
                new ExamAnswer
                {
                    ExamAttemptId = exam2Attempt1.Id,
                    QuestionId = context.Questions.First(q => q.ExamId == examClosed2.Id && q.Text == "¿En qué año cayó el Imperio Romano de Occidente?").Id,
                    SelectedOption = 3,
                    IsCorrect = false,
                    ComentarioAlumno = null
                },
                new ExamAnswer
                {
                    ExamAttemptId = exam2Attempt1.Id,
                    QuestionId = context.Questions.First(q => q.ExamId == examClosed2.Id && q.Text == "¿Quién fue el primer emperador de Roma?").Id,
                    SelectedOption = 2,
                    IsCorrect = true,
                    ComentarioAlumno = null
                },
                new ExamAnswer
                {
                    ExamAttemptId = exam2Attempt1.Id,
                    QuestionId = context.Questions.First(q => q.ExamId == examClosed2.Id && q.Text == "¿En qué año comenzó la Primera Guerra Mundial?").Id,
                    SelectedOption = 1,
                    IsCorrect = true,
                    ComentarioAlumno = null
                }
            );

            var exam2Attempt2 = new ExamAttempt
            {
                ExamId = examClosed2.Id,
                StudentId = student3.Id,
                StartedAt = new DateTime(2026, 10, 29, 14, 0, 0),
                CompletedAt = new DateTime(2026, 10, 29, 14, 35, 0),
                Score = 10.0,
                Validado = false,
                IsCompleted = true
            };
            context.ExamAttempts.Add(exam2Attempt2);
            context.SaveChanges();

            context.ExamAnswers.AddRange(
                new ExamAnswer
                {
                    ExamAttemptId = exam2Attempt2.Id,
                    QuestionId = context.Questions.First(q => q.ExamId == examClosed2.Id && q.Text == "¿En qué año cayó el Imperio Romano de Occidente?").Id,
                    SelectedOption = 2,
                    IsCorrect = true,
                    ComentarioAlumno = null
                },
                new ExamAnswer
                {
                    ExamAttemptId = exam2Attempt2.Id,
                    QuestionId = context.Questions.First(q => q.ExamId == examClosed2.Id && q.Text == "¿Quién fue el primer emperador de Roma?").Id,
                    SelectedOption = 2,
                    IsCorrect = true,
                    ComentarioAlumno = null
                },
                new ExamAnswer
                {
                    ExamAttemptId = exam2Attempt2.Id,
                    QuestionId = context.Questions.First(q => q.ExamId == examClosed2.Id && q.Text == "¿En qué año comenzó la Primera Guerra Mundial?").Id,
                    SelectedOption = 1,
                    IsCorrect = true,
                    ComentarioAlumno = null
                }
            );
        }

        if (!context.Attendances.Any())
        {
            // Asistencia solo a lecciones ya impartidas (hasta el 5 de noviembre) y de matrículas
            // que no están pendientes. Una fila por alumno y lección.
            var present = AttendanceStatus.Present;
            var absent = AttendanceStatus.Absent;
            var late = AttendanceStatus.Late;
            var excused = AttendanceStatus.Excused;

            // Excel (4 lecciones)
            var excelLessons = LessonsOf(context, excelCourse);
            AddAttendances(context, FindEnrollment(context, student1, excelCourse), excelLessons, present, present, present, present);
            AddAttendances(context, FindEnrollment(context, student2, excelCourse), excelLessons, present, late, present, present);
            AddAttendances(context, FindEnrollment(context, student3, excelCourse), excelLessons, present, absent, absent, absent);

            // SQL (3 lecciones)
            var sqlLessons = LessonsOf(context, sqlCourse);
            AddAttendances(context, FindEnrollment(context, student1, sqlCourse), sqlLessons, present, present, excused);
            AddAttendances(context, FindEnrollment(context, student3, sqlCourse), sqlLessons, present, late, present);

            // ASP.NET (las 4 primeras lecciones; las 2 últimas aún no se han dado)
            var aspnetLessons = LessonsOf(context, aspnetCourse);
            AddAttendances(context, FindEnrollment(context, student1, aspnetCourse), aspnetLessons, present, present, present, present);
            AddAttendances(context, FindEnrollment(context, student2, aspnetCourse), aspnetLessons, present, present, late, present);
            AddAttendances(context, FindEnrollment(context, student3, aspnetCourse), aspnetLessons, present, absent, present, absent);

            // Inglés (las 3 primeras lecciones)
            var englishLessons = LessonsOf(context, englishCourse);
            AddAttendances(context, FindEnrollment(context, student2, englishCourse), englishLessons, present, present, present);
            AddAttendances(context, FindEnrollment(context, student3, englishCourse), englishLessons, present, excused, present);

            // Cursos que acaban de empezar: solo el alumno con matrícula activa y las lecciones ya dadas
            AddAttendances(context, FindEnrollment(context, student1, peopleCourse), LessonsOf(context, peopleCourse), present, present);
            AddAttendances(context, FindEnrollment(context, student1, historyCourse), LessonsOf(context, historyCourse), present);

            context.SaveChanges();
        }
    }

    /// <summary>Busca la matrícula de un alumno en un curso (en los datos demo hay una por pareja).</summary>
    private static Enrollment FindEnrollment(ApplicationDbContext context, ApplicationUser student, Course course)
    {
        return context.Enrollments.First(e => e.StudentId == student.Id && e.CourseId == course.Id);
    }

    /// <summary>Devuelve las lecciones de un curso ordenadas por fecha.</summary>
    private static List<Lesson> LessonsOf(ApplicationDbContext context, Course course)
    {
        return context.Lessons.Where(l => l.CourseId == course.Id).OrderBy(l => l.StartDate).ToList();
    }

    /// <summary>Apunta la asistencia de una matrícula a las primeras lecciones, una por cada estado indicado.</summary>
    private static void AddAttendances(
        ApplicationDbContext context,
        Enrollment enrollment,
        List<Lesson> lessons,
        params AttendanceStatus[] statuses)
    {
        for (var i = 0; i < statuses.Length; i++)
        {
            context.Attendances.Add(new Attendance { LessonId = lessons[i].Id, EnrollmentId = enrollment.Id, Status = statuses[i] });
        }
    }


    private static async Task EnsureRoleAsync(RoleManager<IdentityRole> roleManager, string roleName)
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            var result = await roleManager.CreateAsync(new IdentityRole(roleName));
            if (!result.Succeeded)
            {
                throw new InvalidOperationException($"No se pudo crear el rol {roleName}.");
            }
        }
    }

    private static async Task EnsureUserAsync(
        UserManager<ApplicationUser> userManager,
        string username,
        string email,
        string displayName,
        string password,
        string role)
    {
        var user = await userManager.FindByNameAsync(username);
        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = username,
                Email = email,
                DisplayName = displayName,
                EmailConfirmed = true,
                IsActive = true
            };
            var createResult = await userManager.CreateAsync(user, password);
            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException($"No se pudo crear el usuario demo {username}.");
            }
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            var roleResult = await userManager.AddToRoleAsync(user, role);
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException($"No se pudo asignar el rol {role} a {username}.");
            }
        }
    }
}
