-- Static date for all entries
DECLARE @StaticDate DATETIME = '2024-01-15 10:30:00';

PRINT 'Seeding admin';
-- Declare User Id
DECLARE @AdminId UNIQUEIDENTIFIER = '8ab61f63-2938-4055-bad1-3fd925d9f866';

-- Declare Role Id
DECLARE @AdminRoleId UNIQUEIDENTIFIER = 'ba7f4f03-2a56-477d-80a6-c9a88d741100';
DECLARE @UserRoleId UNIQUEIDENTIFIER = 'ca8ebfb1-1db4-472e-99f1-faaeddef1cf0';
DECLARE @InstructorRoleId UNIQUEIDENTIFIER = 'a1d5e85c-cd30-4e5f-8481-c03c8277edb9';

-- Create Roles if they don't exist
IF NOT EXISTS (SELECT 1 FROM AspNetRoles WHERE Name = 'Admin')
BEGIN
    INSERT INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
    VALUES (@AdminRoleId, 'Admin', 'ADMIN', 'T47TWFNPLGZPAKXJEAPE535E4YTIELXZ');
END
ELSE
BEGIN
    SELECT @AdminRoleId = Id FROM AspNetRoles WHERE Name = 'Admin';
END

IF NOT EXISTS (SELECT 1 FROM AspNetRoles WHERE Name = 'User')
BEGIN
    INSERT INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
    VALUES (@UserRoleId, 'User', 'USER', 'T47TWFNPLGZPAKXJEAPE535E4YTIELXZ');
END

IF NOT EXISTS (SELECT 1 FROM AspNetRoles WHERE Name = 'Instructor')
BEGIN
    INSERT INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
    VALUES (@InstructorRoleId, 'Instructor', 'INSTRUCTOR', 'T47TWFNPLGZPAKXJEAPE535E4YTIELXZ');
END

-- Create AspNetUser (ApplicationUser)
-- Password: Admin123! (hashed using ASP.NET Core Identity default hasher)
INSERT INTO AspNetUsers ([Id], [UserName], [NormalizedUserName], [Email], [NormalizedEmail], [EmailConfirmed], [PasswordHash], [SecurityStamp], [ConcurrencyStamp], [PhoneNumber], [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEnd], [LockoutEnabled], [AccessFailedCount])
VALUES (
    @AdminId,
    'admin@test.com',
    'ADMIN@TEST.COM',
    'admin@test.com',
    'ADMIN@TEST.COM',
    1,
    'AQAAAAIAAYagAAAAEEYmORSObtCPUx5GcIpakleZcD7pmZunvwyNLrYuZ5XJJt1Kl8sB4T3NasAtCgxS0Q==',
    'T47TWFNPLGZPAKXJEAPE535E4YTIELXZ',
    '4819efd9-6b75-4c6d-bfa9-34755a806b47',
    NULL, 0, 0, NULL, 1, 0
);

-- Assign Admin role
INSERT INTO AspNetUserRoles (UserId, RoleId)
VALUES (@AdminId, @AdminRoleId);

-- Create DomainUser after
INSERT INTO DomainUsers ([Id], [FullName], [DateOfBirth], [Address], [CreatedDate], [CreatedBy], [LastModified], [LastModifiedBy], [IsDeleted], [DeletedAt])
VALUES 
	(@AdminId, 'Test Administrator', @StaticDate, 'Test Address', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL);

PRINT 'Admin user created successfully!';
PRINT 'Email: admin@test.com';
PRINT 'Password: Admin123!' ;
PRINT ''

PRINT 'Seeding resources';

-- Insert Categories (20 categories)
INSERT INTO [dbo].[Categories] ([Id], [Name], [Slug], [CreatedDate], [CreatedBy], [LastModified], [LastModifiedBy], [IsDeleted], [DeletedAt])
VALUES 
    ('37ecf9ff-4879-45a1-afe8-8118f2db4a92', 'Web Development', 'web-development-283783', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('83d093fc-66ec-4b34-9db2-0f29cbae37a5', 'Data Science', 'data-science-383726', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('7f2613c2-b33f-40a4-8018-53c8d60e7450', 'Mobile Development', 'mobile-development-484848', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('45342056-ff9b-4b91-92da-af474da68598', 'Digital Marketing', 'digital-marketing-282828', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('b8f7e4a3-2c9d-4e1f-8765-3a2b1c4d5e6f', 'Backend Development', 'backend-development-594756', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('c9a8b7d6-5e4f-3c2b-1a9d-8e7f6c5b4a3d', 'Frontend Development', 'frontend-development-683947', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('d1e2f3a4-b5c6-7d8e-9f1a-2b3c4d5e6f7a', 'DevOps & Cloud', 'devops-cloud-372846', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('e2f3a4b5-c6d7-8e9f-1a2b-3c4d5e6f7a8b', 'Database Management', 'database-management-483957', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('f3a4b5c6-d7e8-9f1a-2b3c-4d5e6f7a8b9c', 'Cybersecurity', 'cybersecurity-574628', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('a4b5c6d7-e8f9-1a2b-3c4d-5e6f7a8b9c1d', 'Game Development', 'game-development-685739', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('b5c6d7e8-f9a1-2b3c-4d5e-6f7a8b9c1d2e', 'Artificial Intelligence', 'artificial-intelligence-796841', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('c6d7e8f9-a1b2-3c4d-5e6f-7a8b9c1d2e3f', 'Blockchain & Crypto', 'blockchain-crypto-817952', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('d7e8f9a1-b2c3-4d5e-6f7a-8b9c1d2e3f4a', 'Quality Assurance', 'quality-assurance-928163', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('e8f9a1b2-c3d4-5e6f-7a8b-9c1d2e3f4a5b', 'UI/UX Design', 'ui-ux-design-139274', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('f9a1b2c3-d4e5-6f7a-8b9c-1d2e3f4a5b6c', 'Software Architecture', 'software-architecture-241385', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('a1b2c3d4-e5f6-7a8b-9c1d-2e3f4a5b6c7d', 'Embedded Systems', 'embedded-systems-352496', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('b2c3d4e5-f6a7-8b9c-1d2e-3f4a5b6c7d8e', 'Computer Vision', 'computer-vision-463517', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('c3d4e5f6-a7b8-9c1d-2e3f-4a5b6c7d8e9f', 'Internet of Things', 'internet-of-things-574628', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('d4e5f6a7-b8c9-1d2e-3f4a-5b6c7d8e9f1a', 'Natural Language Processing', 'natural-language-processing-685739', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('e5f6a7b8-c9d1-2e3f-4a5b-6c7d8e9f1a2b', 'Quantum Computing', 'quantum-computing-796841', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL);

-- Insert Tags (40 tags)
INSERT INTO [dbo].[Tags] ([Id], [Name], [Slug], [CreatedDate], [CreatedBy], [LastModified], [LastModifiedBy], [IsDeleted], [DeletedAt])
VALUES 
    ('a6232167-8795-4426-8f28-2aa091bf8481', 'JavaScript', 'javascript-442313', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('ce0cb191-633c-4e0a-8096-71c003b0f258', 'React', 'react-562432', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('dec8b146-ab43-4b55-9de2-3ffdd020dd23', 'Python', 'python-282729', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('640d6dc7-f7df-4b52-8b26-91507b831e68', 'Machine Learning', 'machine-learning-292827', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('47a98871-fb7b-4301-ba59-757fa841f863', 'Flutter', 'flutter-282626', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('dc71ff34-14c9-4710-ac0b-3154bbf86034', 'SEO', 'seo-182628', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('90ee1965-b5a2-492d-801e-cdd9be2982f6', 'API', 'api-291631', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('4f1d2ee4-c8a9-4beb-abe4-62cf5bb07cf3', 'CSS', 'css-183681', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('1a2b3c4d-5e6f-7a8b-9c1d-2e3f4a5b6c7d', 'Node.js', 'nodejs-394752', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('2b3c4d5e-6f7a-8b9c-1d2e-3f4a5b6c7d8e', 'Angular', 'angular-485863', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('3c4d5e6f-7a8b-9c1d-2e3f-4a5b6c7d8e9f', 'Vue.js', 'vuejs-576974', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('4d5e6f7a-8b9c-1d2e-3f4a-5b6c7d8e9f1a', 'TypeScript', 'typescript-618175', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('5e6f7a8b-9c1d-2e3f-4a5b-6c7d8e9f1a2b', 'Java', 'java-729286', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('6f7a8b9c-1d2e-3f4a-5b6c-7d8e9f1a2b3c', 'Spring Boot', 'spring-boot-831397', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('7a8b9c1d-2e3f-4a5b-6c7d-8e9f1a2b3c4d', 'C#', 'csharp-942418', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('8b9c1d2e-3f4a-5b6c-7d8e-9f1a2b3c4d5e', '.NET', 'dotnet-153529', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('9c1d2e3f-4a5b-6c7d-8e9f-1a2b3c4d5e6f', 'PHP', 'php-264631', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('1d2e3f4a-5b6c-7d8e-9f1a-2b3c4d5e6f7a', 'Laravel', 'laravel-375742', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('2e3f4a5b-6c7d-8e9f-1a2b-3c4d5e6f7a8b', 'Go', 'go-486853', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('3f4a5b6c-7d8e-9f1a-2b3c-4d5e6f7a8b9c', 'Rust', 'rust-597964', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('4a5b6c7d-8e9f-1a2b-3c4d-5e6f7a8b9c1d', 'Swift', 'swift-619175', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('5b6c7d8e-9f1a-2b3c-4d5e-6f7a8b9c1d2e', 'Kotlin', 'kotlin-721286', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('6c7d8e9f-1a2b-3c4d-5e6f-7a8b9c1d2e3f', 'React Native', 'react-native-832397', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('7d8e9f1a-2b3c-4d5e-6f7a-8b9c1d2e3f4a', 'AWS', 'aws-943418', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('8e9f1a2b-3c4d-5e6f-7a8b-9c1d2e3f4a5b', 'Docker', 'docker-154529', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('9f1a2b3c-4d5e-6f7a-8b9c-1d2e3f4a5b6c', 'Kubernetes', 'kubernetes-265631', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('39ee517f-35c7-495d-b3d3-401a7f096e55', 'MongoDB', 'mongodb-376742', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('b11a7746-e141-446b-899f-a3027887433f', 'PostgreSQL', 'postgresql-487853', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('e049505e-7e68-4d38-9e0e-3056fa38a138', 'MySQL', 'mysql-598964', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('d76a524a-081d-468f-99bc-d9ec1d5daae9', 'Redis', 'redis-611175', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('e9d95c0f-fc90-4b8e-bb38-6ae2d564e749', 'GraphQL', 'graphql-722286', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('1067ec0c-38e3-4b39-801a-9885fe16695e', 'TensorFlow', 'tensorflow-833397', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('f8aa2233-e7e6-4a2a-87b9-3f35d9784701', 'PyTorch', 'pytorch-944418', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('95949b1a-59cd-458b-9bfd-e8fdb14b8870', 'Unity', 'unity-155529', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('e16b7fd9-66fc-4001-bfd3-dee02a92e2f6', 'Unreal Engine', 'unreal-engine-266631', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('3215eed4-5773-412e-8fde-ebac4e356e3c', 'Git', 'git-377742', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('355e35c9-2090-4baf-8b48-4b2a12e8d21f', 'Jenkins', 'jenkins-488853', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('dca359b4-8db2-46c6-a113-470523390487', 'Selenium', 'selenium-599964', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('9ef6c539-bcbe-43de-87b4-dee10bdbbdd0', 'Figma', 'figma-611175', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('58e96c22-5f83-40a8-9b90-53efa31b1750', 'Blockchain', 'blockchain-722286', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL);

-- Declare variables for IDs to use in relationships
DECLARE @WebDevCategoryId UNIQUEIDENTIFIER = (
    SELECT TOP 1 Id FROM Categories WHERE Name = 'Web Development' ORDER BY CreatedDate DESC
);
DECLARE @DataScienceCategoryId UNIQUEIDENTIFIER = (
    SELECT TOP 1 Id FROM Categories WHERE Name = 'Data Science' ORDER BY CreatedDate DESC
);
DECLARE @MobileCategoryId UNIQUEIDENTIFIER = (
    SELECT TOP 1 Id FROM Categories WHERE Name = 'Mobile Development' ORDER BY CreatedDate DESC
);
DECLARE @MarketingCategoryId UNIQUEIDENTIFIER = (
    SELECT TOP 1 Id FROM Categories WHERE Name = 'Digital Marketing' ORDER BY CreatedDate DESC
);
DECLARE @BackendDevelopmentCategoryId UNIQUEIDENTIFIER = (
    SELECT TOP 1 Id FROM Categories WHERE Name = 'Backend Development' ORDER BY CreatedDate DESC
);
DECLARE @DevopsCategoryId UNIQUEIDENTIFIER = (
    SELECT TOP 1 Id FROM Categories WHERE Name = 'DevOps & Cloud' ORDER BY CreatedDate DESC
);
DECLARE @DatabaseMngCategoryId UNIQUEIDENTIFIER = (
    SELECT TOP 1 Id FROM Categories WHERE Name = 'Database Management' ORDER BY CreatedDate DESC
);
DECLARE @CybersecurityCategoryId UNIQUEIDENTIFIER = (
    SELECT TOP 1 Id FROM Categories WHERE Name = 'Cybersecurity' ORDER BY CreatedDate DESC
);
DECLARE @GameDevelopmentCategoryId UNIQUEIDENTIFIER = (
    SELECT TOP 1 Id FROM Categories WHERE Name = 'Game Development' ORDER BY CreatedDate DESC
);

-- Insert Courses (26 courses with detailed descriptions)
INSERT INTO [dbo].[Courses] ([Id], [Title], [Description], [ShortDescription], [Slug], [ImageUrl], [InstructorId], [CategoryId], [DurationInHours], [Level], [CreatedDate], [CreatedBy], [LastModified], [LastModifiedBy], [IsDeleted], [DeletedAt], [TotalLesson])
VALUES 
    ('f30ac0c2-1513-4803-b99a-7d56dd810a8e', 'Complete React Developer Course', 
     '<h2>Master React from Zero to Hero</h2>
      <p>This comprehensive course will take you from a complete beginner to an advanced React developer. You''ll learn:</p>
      <ul>
        <li><strong>React Fundamentals:</strong> Components, JSX, Props, and State</li>
        <li><strong>Advanced Concepts:</strong> Hooks, Context API, and Performance Optimization</li>
        <li><strong>State Management:</strong> Redux, Zustand, and React Query</li>
        <li><strong>Testing:</strong> Jest, React Testing Library, and E2E testing</li>
        <li><strong>Real Projects:</strong> Build 5+ production-ready applications</li>
      </ul>
      <blockquote>
        <p>"This course transformed my career. The hands-on approach and real-world projects gave me the confidence to land my dream job." - Former Student</p>
      </blockquote>
      <h3>What You''ll Build:</h3>
      <p> Social Media Dashboard<br/>
       E-commerce Platform<br/>
       Analytics Dashboard<br/>
       Music Streaming App<br/>
       Portfolio Website</p>', 
     'Master React with hands-on projects and real-world applications', 
     'complete-react-developer-course', 
     'https://images.unsplash.com/photo-1633356122544-f134324a6cee?w=800&h=450&fit=crop', 
     @AdminId, @WebDevCategoryId, 45, 'Intermediate', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 2),

	 ('f796e2a9-9d75-4356-ad11-ca61734c4f67', 'Full Stack JavaScript Bootcamp', 
     '<h2>Become a Complete Full Stack Developer</h2>
      <p>Master both frontend and backend development with JavaScript. This intensive bootcamp covers:</p>
      <ul>
        <li><strong>Frontend:</strong> HTML5, CSS3, JavaScript ES6+, React, Vue.js</li>
        <li><strong>Backend:</strong> Node.js, Express.js, MongoDB, PostgreSQL</li>
        <li><strong>DevOps:</strong> Docker, AWS deployment, CI/CD pipelines</li>
        <li><strong>Tools:</strong> Git, Webpack, VS Code, Chrome DevTools</li>
        <li><strong>Best Practices:</strong> Clean code, testing, security</li>
      </ul>
      <h3>Career Outcomes:</h3>
      <p>95% of graduates land jobs within 6 months with an average salary increase of 150%.</p>
      <h3>Projects Include:</h3>
      <p> Full-stack social network<br/>
       Cryptocurrency tracker<br/>
       Task management system<br/>
       Real-time multiplayer game</p>', 
     'Complete full stack development bootcamp with JavaScript, React, Node.js', 
     'full-stack-javascript-bootcamp', 
     'https://images.unsplash.com/photo-1461749280684-dccba630e2f6?w=800&h=450&fit=crop', 
     @AdminId, @WebDevCategoryId, 120, 'Beginner', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 8),

    ('660727e2-843d-4276-9aad-53bfcc7a1ad9', 'Advanced CSS and SASS Mastery', 
     '<h2>Become a CSS Expert</h2>
      <p>Master advanced CSS techniques and SASS preprocessing. Learn to create stunning, responsive designs:</p>
      <ul>
        <li><strong>Modern CSS:</strong> Flexbox, Grid, Custom Properties, Animations</li>
        <li><strong>SASS/SCSS:</strong> Variables, Mixins, Functions, Partials</li>
        <li><strong>Architecture:</strong> BEM, SMACSS, Atomic Design principles</li>
        <li><strong>Performance:</strong> CSS optimization, critical CSS, loading strategies</li>
        <li><strong>Tools:</strong> PostCSS, Autoprefixer, CSS Modules</li>
      </ul>
      <h3>What Makes This Different:</h3>
      <p>Unlike other CSS courses, we focus on scalable, maintainable CSS architecture used in enterprise applications.</p>
      <h3>Build These Projects:</h3>
      <p> Component library<br/>
       Responsive dashboard<br/>
       Animation showcase<br/>
       Corporate website</p>', 
     'Master advanced CSS, SASS, animations, and modern layout techniques', 
     'advanced-css-sass-mastery', 
     'https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=800&h=450&fit=crop', 
     @AdminId, @WebDevCategoryId, 28, 'Intermediate', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 6),

    ('c79fe558-e17c-40ff-8277-e7b29b4a1d6d', 'Vue.js Complete Guide', 
     '<h2>Master Vue.js 3 with Composition API</h2>
      <p>Learn Vue.js 3 from scratch and build amazing web applications. This course covers:</p>
      <ul>
        <li><strong>Vue Fundamentals:</strong> Templates, Directives, Components</li>
        <li><strong>Composition API:</strong> Modern Vue 3 patterns and best practices</li>
        <li><strong>State Management:</strong> Vuex, Pinia, and local state</li>
        <li><strong>Routing:</strong> Vue Router for single-page applications</li>
        <li><strong>Testing:</strong> Unit testing with Vitest and Vue Test Utils</li>
      </ul>
      <h3>Why Vue.js?</h3>
      <p>Vue.js is the fastest-growing frontend framework, known for its gentle learning curve and powerful features.</p>
      <h3>Real-World Applications:</h3>
      <p> E-commerce store<br/>
       News aggregator<br/>
       Movie database<br/>
       CRM dashboard</p>', 
     'Complete Vue.js 3 course with Composition API and real projects', 
     'vuejs-complete-guide', 
     'https://images.unsplash.com/photo-1555066931-4365d14bab8c?w=800&h=450&fit=crop', 
     @AdminId, @WebDevCategoryId, 38, 'Beginner', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 6),

    -- Backend Development Courses
    ('eabeebfc-d606-42ff-8e3e-785133db75f3', 'Node.js Backend Mastery', 
     '<h2>Build Scalable Backend Applications</h2>
      <p>Master Node.js backend development and create robust, scalable APIs. Learn:</p>
      <ul>
        <li><strong>Node.js Fundamentals:</strong> Event loop, modules, file system</li>
        <li><strong>Express.js:</strong> Routing, middleware, error handling</li>
        <li><strong>Databases:</strong> MongoDB, PostgreSQL, Redis caching</li>
        <li><strong>Authentication:</strong> JWT, OAuth, passport.js</li>
        <li><strong>Testing:</strong> Mocha, Chai, Supertest</li>
        <li><strong>Deployment:</strong> PM2, Docker, AWS, load balancing</li>
      </ul>
      <h3>Industry Standards:</h3>
      <p>Learn the same patterns and practices used by Netflix, Uber, and other tech giants.</p>
      <h3>Projects You''ll Build:</h3>
      <p> Authentication system<br/>
       REST API with GraphQL<br/>
       Real-time chat application<br/>
       Microservices architecture</p>', 
     'Master Node.js backend development with Express, databases, and deployment', 
     'nodejs-backend-mastery', 
     'https://images.unsplash.com/photo-1558494949-ef010cbdcc31?w=800&h=450&fit=crop', 
     @AdminId, @WebDevCategoryId, 55, 'Intermediate', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 0),

    ('c7362ade-0875-414e-bf1c-84230a24d054', 'Python Django Web Development', 
     '<h2>Build Web Applications with Django</h2>
      <p>Master Django, the web framework for perfectionists with deadlines. This comprehensive course covers:</p>
      <ul>
        <li><strong>Django Fundamentals:</strong> Models, Views, Templates, URLs</li>
        <li><strong>Advanced Features:</strong> Admin interface, Forms, Authentication</li>
        <li><strong>Database:</strong> ORM, migrations, relationships</li>
        <li><strong>APIs:</strong> Django REST Framework, serializers</li>
        <li><strong>Testing:</strong> Unit tests, integration tests</li>
        <li><strong>Deployment:</strong> Heroku, AWS, Docker containers</li>
      </ul>
      <h3>Why Django?</h3>
      <p>Used by Instagram, Pinterest, and Mozilla. Django handles millions of users with ease.</p>
      <h3>Build These Applications:</h3>
      <p> Blog platform<br/>
       E-commerce site<br/>
       Learning management system<br/>
       Hospital management system</p>', 
     'Complete Django web development course with Python and real projects', 
     'python-django-web-development', 
     'https://images.unsplash.com/photo-1526379095098-d400fd0bf935?w=800&h=450&fit=crop', 
     @AdminId, @BackendDevelopmentCategoryId, 42, 'Intermediate', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 0),

    -- Data Science Courses
    ('55190b60-ece0-4bd2-9705-a12819d91e81', 'Machine Learning with Python', 
     '<h2>Master Machine Learning from Scratch</h2>
      <p>Become a machine learning engineer with this comprehensive Python course. Learn:</p>
      <ul>
        <li><strong>ML Fundamentals:</strong> Supervised, unsupervised, reinforcement learning</li>
        <li><strong>Libraries:</strong> NumPy, Pandas, Scikit-learn, TensorFlow, PyTorch</li>
        <li><strong>Algorithms:</strong> Linear regression, SVM, neural networks, clustering</li>
        <li><strong>Data Processing:</strong> Cleaning, feature engineering, visualization</li>
        <li><strong>Deep Learning:</strong> CNNs, RNNs, GANs, transformers</li>
        <li><strong>Deployment:</strong> Flask, FastAPI, cloud platforms</li>
      </ul>
      <h3>Real-World Applications:</h3>
      <p>Work on projects similar to those at Google, Tesla, and OpenAI.</p>
      <h3>Projects Include:</h3>
      <p> House price prediction<br/>
       Image classification<br/>
       Sentiment analysis<br/>
       Chatbot development<br/>
       Stock market prediction</p>', 
     'Complete machine learning course with Python, TensorFlow, and real projects', 
     'machine-learning-python', 
     'https://images.unsplash.com/photo-1555949963-aa79dcee981c?w=800&h=450&fit=crop', 
     @AdminId, @DataScienceCategoryId, 68, 'Intermediate', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 0),

    ('2dd5f277-57ba-4dc5-9a46-ab6128d45747', 'Data Analysis with Python and Pandas', 
     '<h2>Master Data Analysis and Visualization</h2>
      <p>Learn to analyze and visualize data like a professional data analyst. This course covers:</p>
      <ul>
        <li><strong>Python Basics:</strong> Variables, functions, control structures</li>
        <li><strong>Pandas:</strong> DataFrames, data cleaning, manipulation</li>
        <li><strong>NumPy:</strong> Arrays, mathematical operations, statistics</li>
        <li><strong>Visualization:</strong> Matplotlib, Seaborn, Plotly</li>
        <li><strong>Statistics:</strong> Descriptive and inferential statistics</li>
        <li><strong>Real Data:</strong> Work with messy, real-world datasets</li>
      </ul>
      <h3>Career Impact:</h3>
      <p>Data analysts earn 40% more than average professionals. This skill is in high demand across all industries.</p>
      <h3>Analyze These Datasets:</h3>
      <p> Sales performance<br/>
       Healthcare data<br/>
       Movie ratings<br/>
       Climate data<br/>
       Financial markets</p>', 
     'Master data analysis with Python, Pandas, and visualization libraries', 
     'data-analysis-python-pandas', 
     'https://images.unsplash.com/photo-1551288049-bebda4e38f71?w=800&h=450&fit=crop', 
     @AdminId, @DataScienceCategoryId, 35, 'Beginner', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 0),

    -- Mobile Development Courses
    ('9faa3ae7-9a8e-4448-889b-df48c71f6349', 'Flutter Mobile App Development', 
     '<h2>Build Cross-Platform Mobile Apps</h2>
      <p>Master Flutter and Dart to create beautiful mobile applications for iOS and Android. Learn:</p>
      <ul>
        <li><strong>Dart Language:</strong> Syntax, OOP, async programming</li>
        <li><strong>Flutter Widgets:</strong> Stateful, stateless, custom widgets</li>
        <li><strong>Navigation:</strong> Routes, navigation patterns</li>
        <li><strong>State Management:</strong> Provider, Bloc, Riverpod</li>
        <li><strong>APIs:</strong> HTTP requests, JSON parsing, authentication</li>
        <li><strong>Database:</strong> SQLite, Hive, Firebase</li>
        <li><strong>Publishing:</strong> App Store, Google Play deployment</li>
      </ul>
      <h3>Why Flutter?</h3>
      <p>Used by Google, Alibaba, and BMW. One codebase for multiple platforms saves 50% development time.</p>
      <h3>Apps You''ll Build:</h3>
      <p> Social media app<br/>
      Shopping app<br/>
      Music player<br/>
      Fitness tracker<br/>
      Food delivery app</p>', 
     'Complete Flutter course for iOS and Android app development', 
     'flutter-mobile-app-development', 
     'https://images.unsplash.com/photo-1512941937669-90a1b58e7e9c?w=800&h=450&fit=crop', 
     @AdminId, @MobileCategoryId, 52, 'Intermediate', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 2),

    ('3420f56d-e322-4219-86c4-f2161df7f21f', 'React Native Mobile Development', 
     '<h2>Native Mobile Apps with JavaScript</h2>
      <p>Build native mobile applications using React Native and JavaScript. This course includes:</p>
      <ul>
        <li><strong>React Native Basics:</strong> Components, navigation, styling</li>
        <li><strong>Native Modules:</strong> Camera, GPS, push notifications</li>
        <li><strong>State Management:</strong> Redux, Context API, Zustand</li>
        <li><strong>Backend Integration:</strong> REST APIs, GraphQL, real-time data</li>
        <li><strong>Performance:</strong> Optimization, memory management</li>
        <li><strong>Testing:</strong> Jest, Detox, unit and E2E testing</li>
        <li><strong>Deployment:</strong> App Store and Google Play publishing</li>
      </ul>
      <h3>Industry Adoption:</h3>
      <p>Facebook, Instagram, Airbnb, and Uber use React Native for their mobile apps.</p>
      <h3>Build These Apps:</h3>
      <p> Photo sharing app<br/>
       Maps and navigation<br/>
       Messaging app<br/>
       Mobile game<br/>
       Crypto tracker</p>', 
     'Build native mobile apps with React Native and JavaScript', 
     'react-native-mobile-development', 
     'https://images.unsplash.com/photo-1607252650355-f7fd0460ccdb?w=800&h=450&fit=crop', 
     @AdminId, @MobileCategoryId, 48, 'Intermediate', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 0),

    -- DevOps & Cloud Courses
    ('d97d5344-3fd1-4163-b674-7d63f509f947', 'AWS Cloud Solutions Architect', 
     '<h2>Master Amazon Web Services</h2>
      <p>Become an AWS certified solutions architect and design scalable cloud infrastructure. Learn:</p>
      <ul>
        <li><strong>Core Services:</strong> EC2, S3, RDS, Lambda, VPC</li>
        <li><strong>Architecture:</strong> High availability, scalability, security</li>
        <li><strong>Networking:</strong> Load balancers, CDN, Route 53</li>
        <li><strong>Security:</strong> IAM, encryption, compliance</li>
        <li><strong>Monitoring:</strong> CloudWatch, CloudTrail, X-Ray</li>
        <li><strong>DevOps:</strong> CodePipeline, CodeDeploy, Infrastructure as Code</li>
        <li><strong>Cost Optimization:</strong> Billing, reserved instances, auto-scaling</li>
      </ul>
      <h3>Career Boost:</h3>
      <p>AWS certified professionals earn 25% more. This certification is recognized globally.</p>
      <h3>Hands-On Projects:</h3>
      <p> Multi-tier web application<br/>
       CI/CD pipeline<br/>
       Global content delivery<br/>
       Secure data lake<br/>
       Serverless analytics</p>', 
     'Complete AWS cloud solutions architect course with hands-on projects', 
     'aws-cloud-solutions-architect', 
     'https://images.unsplash.com/photo-1451187580459-43490279c0fa?w=800&h=450&fit=crop', 
     @AdminId, @DevopsCategoryId, 65, 'Advanced', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 0),

    ('69e0a6d3-4067-4e1f-9bef-7a57f0b5ac8d', 'Docker and Kubernetes Mastery', 
     '<h2>Master Container Orchestration</h2>
      <p>Learn Docker and Kubernetes to deploy and manage containerized applications at scale. This course covers:</p>
      <ul>
        <li><strong>Docker Fundamentals:</strong> Images, containers, Dockerfile, Docker Compose</li>
        <li><strong>Kubernetes Basics:</strong> Pods, services, deployments, ConfigMaps</li>
        <li><strong>Advanced K8s:</strong> Ingress, persistent volumes, RBAC</li>
        <li><strong>Monitoring:</strong> Prometheus, Grafana, logging</li>
        <li><strong>Security:</strong> Network policies, security contexts</li>
        <li><strong>CI/CD:</strong> GitOps, ArgoCD, Jenkins integration</li>
        <li><strong>Cloud Platforms:</strong> EKS, GKE, AKS deployment</li>
      </ul>
      <h3>Industry Demand:</h3>
      <p>Kubernetes skills are required by 70% of DevOps job postings. Master the technology that runs Netflix, Spotify, and Pinterest.</p>
      <h3>Real-World Scenarios:</h3>
      <p> Microservices deployment<br/>
       Zero-downtime updates<br/>
       Monitoring and alerting<br/>
       Security hardening<br/>
       Multi-region clusters</p>', 
     'Master Docker and Kubernetes for container orchestration and deployment', 
     'docker-kubernetes-mastery', 
     'https://images.unsplash.com/photo-1605745341112-85968b19335b?w=800&h=450&fit=crop', 
     @AdminId, @DevopsCategoryId, 58, 'Advanced', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 0),

    -- Database Management Courses
    ('859c8cc8-222e-47f3-aada-aef52f9176c4', 'PostgreSQL Database Administration', 
     '<h2>Master Advanced Database Management</h2>
      <p>Become a PostgreSQL expert and manage enterprise-grade databases. Learn:</p>
      <ul>
        <li><strong>Installation & Setup:</strong> Configuration, security, user management</li>
        <li><strong>SQL Mastery:</strong> Complex queries, joins, window functions</li>
        <li><strong>Performance:</strong> Indexing, query optimization, EXPLAIN plans</li>
        <li><strong>Administration:</strong> Backup, recovery, replication</li>
        <li><strong>Advanced Features:</strong> JSON, full-text search, extensions</li>
        <li><strong>Monitoring:</strong> Performance tuning, log analysis</li>
        <li><strong>High Availability:</strong> Clustering, failover, load balancing</li>
      </ul>
      <h3>PostgreSQL Advantages:</h3>
      <p>Used by Apple, Netflix, and Reddit. PostgreSQL is the most advanced open-source database.</p>
      <h3>Practical Projects:</h3>
      <p> Banking system database<br/>
       Analytics warehouse<br/>
       Search engine backend<br/>
       Mobile app API<br/>
       Multi-tenant SaaS</p>', 
     'Complete PostgreSQL database administration and performance tuning', 
     'postgresql-database-administration', 
     'https://images.unsplash.com/photo-1544383835-bda2bc66a55d?w=800&h=450&fit=crop', 
     @AdminId, @DatabaseMngCategoryId, 45, 'Advanced', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 0),

    -- Cybersecurity Courses
    ('85be3b1b-b2c3-4cbd-9475-22ddea184c75', 'Ethical Hacking and Penetration Testing', 
     '<h2>Learn Cybersecurity and Ethical Hacking</h2>
      <p>Master ethical hacking techniques and protect systems from cyber threats. This comprehensive course covers:</p>
      <ul>
        <li><strong>Security Fundamentals:</strong> CIA triad, threat modeling, risk assessment</li>
        <li><strong>Network Security:</strong> Nmap, Wireshark, packet analysis</li>
        <li><strong>Web Application Security:</strong> OWASP Top 10, SQL injection, XSS</li>
        <li><strong>System Hacking:</strong> Windows, Linux exploitation techniques</li>
        <li><strong>Wireless Security:</strong> WiFi cracking, Bluetooth attacks</li>
        <li><strong>Social Engineering:</strong> Phishing, pretexting, physical security</li>
        <li><strong>Report Writing:</strong> Professional penetration testing reports</li>
      </ul>
      <h3>Certification Preparation:</h3>
      <p>Prepare for CEH, OSCP, and CISSP certifications. Ethical hackers earn $120,000+ annually.</p>
      <h3>Hands-On Labs:</h3>
      <p> Vulnerability assessment<br/>
       Web app penetration testing<br/>
       Network reconnaissance<br/>
       System exploitation<br/>
       Mobile security testing</p>', 
     'Complete ethical hacking course with penetration testing and cybersecurity', 
     'ethical-hacking-penetration-testing', 
     'https://images.unsplash.com/photo-1550751827-4bd374c3f58b?w=800&h=450&fit=crop', 
     @AdminId, @CybersecurityCategoryId, 72, 'Advanced', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 0),

    -- Game Development Courses
    ('f3676ba8-2f3f-47e3-997e-fda621061d66', 'Unity Game Development Complete Course', 
     '<h2>Create Amazing Games with Unity</h2>
      <p>Master Unity game development and create professional games for multiple platforms. Learn:</p>
      <ul>
        <li><strong>Unity Basics:</strong> Interface, GameObjects, Components, Prefabs</li>
        <li><strong>C# Programming:</strong> Variables, functions, OOP, design patterns</li>
        <li><strong>2D Games:</strong> Sprites, animations, physics, tile maps</li>
        <li><strong>3D Games:</strong> Meshes, materials, lighting, particle systems</li>
        <li><strong>Game Mechanics:</strong> Player movement, AI, collision detection</li>
        <li><strong>UI/UX:</strong> Menus, HUD, responsive design</li>
        <li><strong>Publishing:</strong> Steam, mobile stores, WebGL deployment</li>
      </ul>
      <h3>Industry Insights:</h3>
      <p>Unity powers 50% of mobile games and is used by Hearthstone, Cuphead, and Monument Valley.</p>
      <h3>Games You''ll Create:</h3>
      <p> 2D platformer<br/>
       3D racing game<br/>
       Puzzle game<br/>
       RPG combat system<br/>
       Mobile runner game</p>', 
     'Complete Unity game development course with C# and multiple game projects', 
     'unity-game-development-complete', 
     'https://images.unsplash.com/photo-1493711662062-fa541adb3fc8?w=800&h=450&fit=crop', 
     @AdminId, @GameDevelopmentCategoryId, 88, 'Intermediate', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 0),

    ('ab2559e5-29f9-4974-a7d6-dff87581f4c4', 'Python for Data Science Masterclass', 
     '<h2>Unlock the Power of Data with Python</h2>
      <p>Dive deep into the world of data science with Python. This course covers everything from basic programming to advanced machine learning:</p>
      <ul>
        <li><strong>Python Basics:</strong> Syntax, Data Types, and Control Structures</li>
        <li><strong>Data Manipulation:</strong> Pandas, NumPy, and Data Cleaning</li>
        <li><strong>Visualization:</strong> Matplotlib, Seaborn, and Plotly</li>
        <li><strong>Machine Learning:</strong> Scikit-learn, TensorFlow, and Keras</li>
        <li><strong>Real Analysis:</strong> Work with real datasets from Kaggle</li>
      </ul>
      <h3>Industry-Relevant Projects:</h3>
      <p> <strong>House Price Prediction:</strong> Build a regression model<br/>
       <strong>Stock Market Analysis:</strong> Time series forecasting<br/>
       <strong>Customer Segmentation:</strong> Clustering algorithms<br/>
       <strong>Sentiment Analysis:</strong> NLP with real Twitter data</p>
      <p><em>Perfect for aspiring data scientists, analysts, and anyone interested in making data-driven decisions.</em></p>', 
     'Learn Python for data analysis, visualization, and machine learning', 
     'python-data-science-masterclass', 
     'https://images.unsplash.com/photo-1551288049-bebda4e38f71?w=800&h=450&fit=crop', 
     @AdminId, @DataScienceCategoryId, 60, 'Beginner', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 2),

    ('9ddc580d-b50d-4aaa-b0ea-8fb96c76745e', 'Digital Marketing Strategy 2024', 
     '<h2>Master Modern Digital Marketing</h2>
      <p>Stay ahead of the curve with the latest digital marketing strategies and tools:</p>
      <ul>
        <li><strong>SEO Mastery:</strong> On-page, Off-page, and Technical SEO</li>
        <li><strong>Social Media Marketing:</strong> Instagram, TikTok, LinkedIn strategies</li>
        <li><strong>PPC Advertising:</strong> Google Ads, Facebook Ads, and optimization</li>
        <li><strong>Content Marketing:</strong> Storytelling, video content, and copywriting</li>
        <li><strong>Analytics & Tracking:</strong> Google Analytics 4, conversion tracking</li>
      </ul>
      <h3> Campaign Types You''ll Master:</h3>
      <p> Social media campaigns that go viral<br/>
       SEO strategies that rank #1 on Google<br/>
       PPC campaigns with 300%+ ROI<br/>
       Email sequences that convert at 25%+</p>
      <blockquote style="background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; padding: 20px; border-radius: 10px;">
        <p><strong>"This course helped me increase my client''s revenue by 400% in just 6 months!"</strong><br/>
        - Marketing Manager, Tech Startup</p>
      </blockquote>', 
     'Learn modern digital marketing strategies that actually work', 
     'digital-marketing-strategy-2024', 
     'https://images.unsplash.com/photo-1460925895917-afdab827c52f?w=800&h=450&fit=crop', 
     @AdminId, @MarketingCategoryId, 30, 'Beginner', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 0),

    ('fb9efb3a-73d8-46eb-9b24-37ab1b3758c7', 'Full Stack JavaScript Development', 
     '<h2>Become a Complete JavaScript Developer</h2>
      <p>Master both frontend and backend development with JavaScript and Node.js:</p>
      <ul>
        <li><strong>Frontend:</strong> HTML5, CSS3, JavaScript ES6+, React</li>
        <li><strong>Backend:</strong> Node.js, Express.js, MongoDB, PostgreSQL</li>
        <li><strong>DevOps:</strong> Docker, AWS, CI/CD pipelines</li>
        <li><strong>Testing:</strong> Unit tests, integration tests, TDD</li>
        <li><strong>Security:</strong> Authentication, authorization, best practices</li>
      </ul>
      <p><strong> Technology Stack:</strong> MERN (MongoDB, Express, React, Node.js)</p>', 
     'Master full-stack development with JavaScript, React, and Node.js', 
     'full-stack-javascript-development', 
     'https://images.unsplash.com/photo-1627398242454-45a1465c2479?w=800&h=450&fit=crop', 
     @AdminId, @WebDevCategoryId, 70, 'Advanced', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 0),

    ('0afe2c0c-7ab1-47f7-a042-ee684d846185', 'iOS App Development with Swift', 
     '<h2>Create Native iOS Applications</h2>
      <p>Learn Swift and iOS development to build professional iPhone and iPad apps:</p>
      <ul>
        <li><strong>Swift Programming:</strong> Syntax, optionals, closures, protocols</li>
        <li><strong>UIKit & SwiftUI:</strong> Interface design and user experience</li>
        <li><strong>Core Data:</strong> Local data storage and management</li>
        <li><strong>Networking:</strong> REST APIs, URLSession, async/await</li>
        <li><strong>App Store:</strong> Publishing, monetization, analytics</li>
      </ul>
      <p> <strong>Apps Built:</strong> Weather app, Social network, Photo editor, Game</p>', 
     'Develop native iOS apps using Swift and Xcode', 
     'ios-app-development-swift', 
     'https://images.unsplash.com/photo-1621839673705-6617adf9e890?w=800&h=450&fit=crop', 
     @AdminId, @MobileCategoryId, 50, 'Intermediate', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 0),

    ('42a4405f-4475-400c-a4ed-d593676d321d', 'Advanced CSS and Responsive Design', 
     '<h2>Master Modern CSS Techniques</h2>
      <p>Create stunning, responsive websites with advanced CSS:</p>
      <ul>
        <li><strong>CSS Grid & Flexbox:</strong> Modern layout techniques</li>
        <li><strong>CSS Animations:</strong> Keyframes, transitions, transforms</li>
        <li><strong>Responsive Design:</strong> Mobile-first approach, breakpoints</li>
        <li><strong>CSS Preprocessors:</strong> Sass, Less, PostCSS</li>
        <li><strong>CSS Architecture:</strong> BEM, SMACSS, CSS-in-JS</li>
      </ul>
      <p> <strong>Projects:</strong> Portfolio website, Landing pages, CSS animations showcase</p>', 
     'Master advanced CSS techniques for beautiful, responsive websites', 
     'advanced-css-responsive-design', 
     'https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=800&h=450&fit=crop', 
     @AdminId, @WebDevCategoryId, 25, 'Intermediate', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 0),

    ('545aa4fc-0413-441b-bde4-a4691f8ffbf9', 'Data Visualization with D3.js', 
     '<h2>Create Interactive Data Visualizations</h2>
      <p>Master D3.js to build stunning, interactive charts and visualizations:</p>
      <ul>
        <li><strong>D3 Fundamentals:</strong> Selections, data binding, scales</li>
        <li><strong>Chart Types:</strong> Bar charts, line charts, scatter plots, maps</li>
        <li><strong>Interactivity:</strong> Hover effects, animations, brushing</li>
        <li><strong>Real-time Data:</strong> Live updates, streaming data</li>
        <li><strong>Dashboard Creation:</strong> Multi-chart dashboards</li>
      </ul>
      <p> <strong>Visualizations:</strong> Interactive maps, Real-time dashboards, Data stories</p>', 
     'Build interactive data visualizations with D3.js and JavaScript', 
     'data-visualization-d3js', 
     'https://images.unsplash.com/photo-1551288049-bebda4e38f71?w=800&h=450&fit=crop', 
     @AdminId, @DataScienceCategoryId, 35, 'Advanced', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 0),

    ('55622ed3-3056-4862-b4f9-0b3682e3916b', 'Android Development with Kotlin', 
     '<h2>Build Modern Android Apps</h2>
      <p>Learn Kotlin and Android development to create professional mobile applications:</p>
      <ul>
        <li><strong>Kotlin Programming:</strong> Modern syntax, null safety, coroutines</li>
        <li><strong>Android Architecture:</strong> MVVM, Clean Architecture, Jetpack</li>
        <li><strong>UI Development:</strong> Jetpack Compose, Material Design</li>
        <li><strong>Data Management:</strong> Room database, Retrofit, Dagger Hilt</li>
        <li><strong>Testing:</strong> Unit tests, UI tests, instrumentation tests</li>
      </ul>
      <p> <strong>Apps Created:</strong> News reader, Chat app, Fitness tracker, Music player</p>', 
     'Develop Android apps using Kotlin and modern Android architecture', 
     'android-development-kotlin', 
     'https://images.unsplash.com/photo-1607252650355-f7fd0460ccdb?w=800&h=450&fit=crop', 
     @AdminId, @MobileCategoryId, 45, 'Intermediate', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 0),

    ('b5f47ba5-5595-4470-b057-cbd8a56ba2c0', 'Social Media Marketing Mastery', 
     '<h2>Dominate Social Media Platforms</h2>
      <p>Learn to create viral content and grow engaged audiences across all platforms:</p>
      <ul>
        <li><strong>Platform Strategies:</strong> Instagram, TikTok, YouTube, LinkedIn</li>
        <li><strong>Content Creation:</strong> Video editing, graphic design, copywriting</li>
        <li><strong>Community Building:</strong> Engagement strategies, influencer partnerships</li>
        <li><strong>Analytics:</strong> Performance tracking, ROI measurement</li>
        <li><strong>Monetization:</strong> Sponsorships, affiliate marketing, product sales</li>
      </ul>
      <p> <strong>Results:</strong> Grow from 0 to 100K followers, Generate $10K+ monthly revenue</p>', 
     'Master social media marketing across all major platforms', 
     'social-media-marketing-mastery', 
     'https://images.unsplash.com/photo-1611926653458-09294b3142bf?w=800&h=450&fit=crop', 
     @AdminId, @MarketingCategoryId, 28, 'Beginner', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 0),

    ('6ec670e0-98cf-4a69-b7c7-cb6dd275a14b', 'Big Data Analytics with Apache Spark', 
     '<h2>Process Large-Scale Data</h2>
      <p>Learn to work with massive datasets using Apache Spark and big data technologies:</p>
      <ul>
        <li><strong>Spark Fundamentals:</strong> RDDs, DataFrames, Spark SQL</li>
        <li><strong>Data Processing:</strong> ETL pipelines, data cleaning, transformations</li>
        <li><strong>Machine Learning:</strong> MLlib, distributed ML algorithms</li>
        <li><strong>Streaming:</strong> Real-time data processing, Kafka integration</li>
        <li><strong>Cloud Deployment:</strong> AWS EMR, Azure HDInsight, Google Dataproc</li>
      </ul>
      <p> <strong>Big Data Projects:</strong> Real-time analytics, Recommendation engine, Fraud detection</p>', 
     'Master big data processing with Apache Spark and distributed computing', 
     'big-data-analytics-spark', 
     'https://images.unsplash.com/photo-1518186285589-2f7649de83e0?w=800&h=450&fit=crop', 
     @AdminId, @DataScienceCategoryId, 50, 'Advanced', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 0),

    ('d7af67af-e067-433d-b6e2-3964fb4b3d60', 'E-commerce SEO Optimization', 
     '<h2>Dominate E-commerce Search Rankings</h2>
      <p>Specialized SEO strategies for e-commerce websites and online stores:</p>
      <ul>
        <li><strong>Technical SEO:</strong> Site speed, mobile optimization, schema markup</li>
        <li><strong>Product SEO:</strong> Product descriptions, image optimization, reviews</li>
        <li><strong>Category Pages:</strong> Faceted navigation, internal linking</li>
        <li><strong>Content Marketing:</strong> Blog content, buying guides, comparisons</li>
        <li><strong>Analytics:</strong> Conversion tracking, revenue attribution</li>
      </ul>
      <p> <strong>Case Studies:</strong> 300% organic traffic increase, $50K+ monthly revenue from SEO</p>', 
     'Optimize e-commerce websites for search engines and increase sales', 
     'ecommerce-seo-optimization', 
     'https://images.unsplash.com/photo-1556742049-0cfed4f6a45d?w=800&h=450&fit=crop', 
     @AdminId, @MarketingCategoryId, 20, 'Intermediate', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 0),

    ('5383ddc6-e7cc-4098-873d-79139a3f2b31', 'Angular Enterprise Development', 
     '<h2>Build Large-Scale Angular Applications</h2>
      <p>Master Angular for enterprise-level application development:</p>
      <ul>
        <li><strong>Angular Fundamentals:</strong> Components, services, dependency injection</li>
        <li><strong>Advanced Patterns:</strong> State management, lazy loading, micro-frontends</li>
        <li><strong>Testing Strategy:</strong> Unit tests, integration tests, E2E testing</li>
        <li><strong>Performance:</strong> Change detection, OnPush strategy, tree shaking</li>
        <li><strong>Enterprise Features:</strong> Authentication, authorization, monitoring</li>
      </ul>', 
     'Develop enterprise-grade applications with Angular and TypeScript', 
     'angular-enterprise-development', 
     'https://images.unsplash.com/photo-1555949963-aa79dcee981c?w=800&h=450&fit=crop', 
     @AdminId, @WebDevCategoryId, 65, 'Advanced', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 0);

-- Get some course IDs for creating sections and other related data
DECLARE @ReactCourseId UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Courses WHERE Title = 'Complete React Developer Course' ORDER BY CreatedDate DESC);
DECLARE @PythonCourseId UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Courses WHERE Title = 'Python for Data Science Masterclass' ORDER BY CreatedDate DESC);
DECLARE @FlutterCourseId UNIQUEIDENTIFIER = ( SELECT TOP 1 Id FROM Courses  WHERE Title = 'Flutter Mobile App Development' ORDER BY CreatedDate DESC);
DECLARE @CssCourseId UNIQUEIDENTIFIER = ( SELECT TOP 1 Id FROM Courses WHERE Title = 'Advanced CSS and SASS Mastery' ORDER BY CreatedDate DESC);
DECLARE @VueCourseId UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Courses WHERE Title = 'Vue.js Complete Guide' ORDER BY CreatedDate DESC);
DECLARE @JsCourseId UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Courses WHERE Title = 'Full Stack JavaScript Bootcamp' ORDER BY CreatedDate DESC);

DECLARE @FullStackCourseId UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Courses WHERE Title = 'Full Stack JavaScript Development');
DECLARE @SEOCourseId UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Courses WHERE Title = 'E-commerce SEO Optimization');

-- Insert Sections for React Course
INSERT INTO [dbo].[Sections] ([Id], [CourseId], [Name], [PreviousId], [NextId], [CreatedDate], [CreatedBy], [LastModified], [LastModifiedBy], [IsDeleted], [DeletedAt])
VALUES 
    ('c0bdea9e-5da7-4b86-9ef0-ec63b58e2573', @ReactCourseId, 'React Fundamentals', NULL, '19d716b0-8860-4261-ba92-f73817782776', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('19d716b0-8860-4261-ba92-f73817782776', @ReactCourseId, 'State Management', 'c0bdea9e-5da7-4b86-9ef0-ec63b58e2573', 'f2f0a396-b418-48d8-9302-5bcb1b7d7dec', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('f2f0a396-b418-48d8-9302-5bcb1b7d7dec', @ReactCourseId, 'Advanced React Patterns', '19d716b0-8860-4261-ba92-f73817782776', NULL, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL);

-- Insert Sections for Python Course
INSERT INTO [dbo].[Sections] ([Id], [CourseId], [Name], [PreviousId], [NextId], [CreatedDate], [CreatedBy], [LastModified], [LastModifiedBy], [IsDeleted], [DeletedAt])
VALUES 
    ('d9530f60-0f03-4ec1-b367-0362a9874059', @PythonCourseId, 'Python Basics', NULL, '46d08da2-fa40-4d42-8b8a-9893f86881f1', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('46d08da2-fa40-4d42-8b8a-9893f86881f1', @PythonCourseId, 'Data Analysis with Pandas', 'd9530f60-0f03-4ec1-b367-0362a9874059', 'f1d26cbc-189a-4b2b-8c3a-4a1824d609a6', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('f1d26cbc-189a-4b2b-8c3a-4a1824d609a6', @PythonCourseId, 'Machine Learning Fundamentals', '46d08da2-fa40-4d42-8b8a-9893f86881f1', NULL, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL);

-- Insert Sections for Flutter Course
INSERT INTO [dbo].[Sections] ([Id], [CourseId], [Name], [PreviousId], [NextId], [CreatedDate], [CreatedBy], [LastModified], [LastModifiedBy], [IsDeleted], [DeletedAt])
VALUES 
    ('d2de7c71-1a7b-4a0d-b066-1745d9260d64', @FlutterCourseId, 'Flutter Basics', NULL, '49ca246b-c69f-4f1c-8779-b5a55008c5ca', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('49ca246b-c69f-4f1c-8779-b5a55008c5ca', @FlutterCourseId, 'Building UI Components', 'd2de7c71-1a7b-4a0d-b066-1745d9260d64', NULL, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL);

-- Insert additional Sections for CSS Course
INSERT INTO [dbo].[Sections] ([Id], [CourseId], [Name], [PreviousId], [NextId], [CreatedDate], [CreatedBy], [LastModified], [LastModifiedBy], [IsDeleted], [DeletedAt])
VALUES 
    ('990a7468-cac3-4852-94d1-5d0a9965998d', @CssCourseId, 'CSS Fundamentals', NULL, '08a01e18-26ea-49fa-b8e6-6a8936312160', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('08a01e18-26ea-49fa-b8e6-6a8936312160', @CssCourseId, 'Advanced Selectors and Layout', '990a7468-cac3-4852-94d1-5d0a9965998d', '5dda737b-adfb-4811-8f0a-0ba6c61b2a45', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('5dda737b-adfb-4811-8f0a-0ba6c61b2a45', @CssCourseId, 'SASS and CSS Preprocessing', '08a01e18-26ea-49fa-b8e6-6a8936312160', NULL, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL);

-- Insert additional Sections for Vue Course
INSERT INTO [dbo].[Sections] ([Id], [CourseId], [Name], [PreviousId], [NextId], [CreatedDate], [CreatedBy], [LastModified], [LastModifiedBy], [IsDeleted], [DeletedAt])
VALUES 
    ('0500e805-2963-4592-ac1c-bc0fd38d0146', @VueCourseId, 'Vue.js Basics', NULL, '6e1ebfaa-bd74-4c4b-9bc7-09d632370237', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('6e1ebfaa-bd74-4c4b-9bc7-09d632370237', @VueCourseId, 'Components and Data Binding', '0500e805-2963-4592-ac1c-bc0fd38d0146', '8514ce44-4ad6-4966-8c62-21697fef08d9', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('8514ce44-4ad6-4966-8c62-21697fef08d9', @VueCourseId, 'Vue Router and State Management', '6e1ebfaa-bd74-4c4b-9bc7-09d632370237', NULL, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL);

-- Insert additional Sections for JavaScript Course
INSERT INTO [dbo].[Sections] ([Id], [CourseId], [Name], [PreviousId], [NextId], [CreatedDate], [CreatedBy], [LastModified], [LastModifiedBy], [IsDeleted], [DeletedAt])
VALUES 
    ('1289bbf4-faa2-401f-9f89-9ca75d1bac66', @JsCourseId, 'JavaScript Fundamentals', NULL, '280453c4-dc8f-4327-b647-f154b0aba3d9', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('280453c4-dc8f-4327-b647-f154b0aba3d9', @JsCourseId, 'DOM Manipulation and Events', '1289bbf4-faa2-401f-9f89-9ca75d1bac66', 'a0e6e42d-d788-4c8b-8198-5c39e475d5fb', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('a0e6e42d-d788-4c8b-8198-5c39e475d5fb', @JsCourseId, 'Asynchronous JavaScript', '280453c4-dc8f-4327-b647-f154b0aba3d9', '4c367903-35b7-43f3-a6e7-b83943967967', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('4c367903-35b7-43f3-a6e7-b83943967967', @JsCourseId, 'Node.js and Backend Development', 'a0e6e42d-d788-4c8b-8198-5c39e475d5fb', NULL, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL);

-- Get section IDs for lessons and quizzes
DECLARE @ReactBasicsSection UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Sections WHERE Name = 'React Fundamentals');
DECLARE @ReactBasicsSection2 UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Sections WHERE Name = 'State Management');
DECLARE @ReactBasicsSection3 UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Sections WHERE Name = 'Advanced React Patterns');

DECLARE @PythonBasicsSection UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Sections WHERE Name = 'Python Basics');

DECLARE @FlutterBasicsSection UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Sections WHERE Name = 'Flutter Basics');
DECLARE @FlutterBuildingSection UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Sections WHERE Name = 'Building UI Components');

-- Get additional section IDs for lessons
DECLARE @CssFundamentalsSection UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Sections WHERE Name = 'CSS Fundamentals');
DECLARE @CssAdvancedSection UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Sections WHERE Name = 'Advanced Selectors and Layout');
DECLARE @SassSection UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Sections WHERE Name = 'SASS and CSS Preprocessing');

DECLARE @VueBasicsSection UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Sections WHERE Name = 'Vue.js Basics');
DECLARE @VueComponentsSection UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Sections WHERE Name = 'Components and Data Binding');
DECLARE @VueRouterSection UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Sections WHERE Name = 'Vue Router and State Management');

DECLARE @JsFundamentalsSection UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Sections WHERE Name = 'JavaScript Fundamentals');
DECLARE @JsDomSection UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Sections WHERE Name = 'DOM Manipulation and Events');
DECLARE @JsAsyncSection UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Sections WHERE Name = 'Asynchronous JavaScript');
DECLARE @JsNodeSection UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Sections WHERE Name = 'Node.js and Backend Development');

-- Insert Lessons
INSERT INTO [dbo].[Lessons] ([Id], [SectionId], [Title], [Description], [Slug], [VideoUrl], [Content], [PreviousId], [NextId], [DurationInMinutes], [CreatedDate], [CreatedBy], [LastModified], [LastModifiedBy], [IsDeleted], [DeletedAt])
VALUES 
    ('e6303af3-cde9-48ee-9b80-650eb335e742', @ReactBasicsSection, 'Introduction to React', 'Learn the basics of React library and its core concepts', 'introduction-to-react', 'https://www.youtube.com/embed/SqcY0GlETPk?si=-u75OH8m4Cs36BHC', '<h2>What is React?</h2><p>React is a JavaScript library for building user interfaces...</p>', NULL, '0e8d2fd9-e4c3-45f4-8504-c260af44e521', 25, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('0e8d2fd9-e4c3-45f4-8504-c260af44e521', @ReactBasicsSection, 'JSX and Components', 'Understanding JSX syntax and creating your first components', 'jsx-and-components', 'https://youtu.be/wIyHSOugGGw?feature=shared', '<h2>JSX Syntax</h2><p>JSX allows you to write HTML-like syntax in JavaScript...</p>', 'e6303af3-cde9-48ee-9b80-650eb335e742', NULL, 30, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    
	('1832b61a-4358-4bd5-90e6-3ba578b83d13', @ReactBasicsSection2, 'React Setup & Overview', 'Set up your React environment and understand the development workflow.', 'react-setup-overview', 'https://www.youtube.com/embed/dQw4w9WgXcQ?si=Xd0jJuDh6zGMnJB2', '<h2>Setting Up React</h2><p>This lesson walks through creating your first React app using Create React App...</p>', NULL, 'bc55ee4f-9daa-42f4-bf37-375ccbfed299', 20, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
	('bc55ee4f-9daa-42f4-bf37-375ccbfed299', @ReactBasicsSection2, 'React Functional Components', 'Learn how to create and use functional components in React.', 'react-functional-components', 'https://www.youtube.com/embed/dQw4w9WgXcQ?si=Xd0jJuDh6zGMnJB2', '<h2>Functional Components</h2><p>React functional components are basic building blocks...</p>', '1832b61a-4358-4bd5-90e6-3ba578b83d13', '618f46fc-e272-4238-8911-d76c91faea04', 25, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
	('618f46fc-e272-4238-8911-d76c91faea04', @ReactBasicsSection2, 'Props and Reusability', 'Understand how props work and how to create reusable components.', 'react-props-reusability', 'https://www.youtube.com/embed/SqcY0GlETPk?si=-u75OH8m4Cs36BHC', '<h2>Using Props</h2><p>Props let you pass data to components...</p>', 'bc55ee4f-9daa-42f4-bf37-375ccbfed299', NULL, 30, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),

	('60fad009-f1af-4564-9460-eaa88de3af65', @ReactBasicsSection3, 'Hooks Introduction', 'Explore useState and useEffect hooks in React.', 'hooks-introduction', 'https://www.youtube.com/embed/dQw4w9WgXcQ?si=Xd0jJuDh6zGMnJB2', '<h2>Introducing Hooks</h2><p>Hooks allow function components to manage state and lifecycle...</p>', NULL, '83d9dbb7-1a63-4bb6-900b-f306e93650b7', 25, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
	('83d9dbb7-1a63-4bb6-900b-f306e93650b7', @ReactBasicsSection3, 'Working with useState', 'Deep dive into managing local component state using useState.', 'react-usestate', 'https://www.youtube.com/embed/dQw4w9WgXcQ?si=Xd0jJuDh6zGMnJB2', '<h2>useState Hook</h2><p>useState lets you add state to functional components...</p>', '60fad009-f1af-4564-9460-eaa88de3af65', 'd37c8cfa-1eb3-4c93-a727-9d7f1a9ffb0e', 30, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
	('d37c8cfa-1eb3-4c93-a727-9d7f1a9ffb0e', @ReactBasicsSection3, 'Understanding useEffect', 'Learn how to handle side effects in functional components.', 'react-useeffect', 'https://www.youtube.com/embed/dQw4w9WgXcQ?si=Xd0jJuDh6zGMnJB2', '<h2>useEffect Hook</h2><p>useEffect helps you perform side effects such as fetching data...</p>', '83d9dbb7-1a63-4bb6-900b-f306e93650b7', NULL, 35, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),

	('2c9e9ab3-35af-4c1f-82d8-2420dbb12ada', @PythonBasicsSection, 'Python Variables and Data Types', 'Learn about Python variables, strings, numbers, and lists', 'python-variables-data-types', 'https://www.youtube.com/embed/dQw4w9WgXcQ?si=Xd0jJuDh6zGMnJB2', '<h2>Python Data Types</h2><p>Python has several built-in data types...</p>', NULL, 'ed9c02e9-9c05-4a16-b252-fe8751f8d830', 20, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('ed9c02e9-9c05-4a16-b252-fe8751f8d830', @PythonBasicsSection, 'Control Structures in Python', 'Master if statements, loops, and functions', 'python-control-structures', 'https://www.youtube.com/embed/dQw4w9WgXcQ?si=Xd0jJuDh6zGMnJB2', '<h2>Control Flow</h2><p>Learn how to control program flow with conditionals and loops...</p>', '2c9e9ab3-35af-4c1f-82d8-2420dbb12ada', NULL, 35, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    
	('0e52342a-38db-4574-925f-fa14d3db727c', @FlutterBasicsSection, 'Flutter Installation and Setup', 'Set up your development environment for Flutter', 'flutter-installation-setup', 'https://www.youtube.com/embed/dQw4w9WgXcQ?si=Xd0jJuDh6zGMnJB2', '<h2>Getting Started</h2><p>Install Flutter SDK and set up your IDE...</p>', NULL, '8dc43831-457f-449f-a65f-9f73176c095e', 15, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('8dc43831-457f-449f-a65f-9f73176c095e', @FlutterBasicsSection, 'Your First Flutter App', 'Create and run your first Flutter application', 'first-flutter-app', 'https://www.youtube.com/embed/dQw4w9WgXcQ?si=Xd0jJuDh6zGMnJB2', '<h2>Hello World App</h2><p>Build your first Flutter app step by step...</p>', '0e52342a-38db-4574-925f-fa14d3db727c', NULL, 40, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL);

-- ===== CSS Lessons =====
DECLARE @Css1 UNIQUEIDENTIFIER = 'f1f4baba-4521-4c41-b51a-6e3ed0894eb0';
DECLARE @Css2 UNIQUEIDENTIFIER = 'd21e7d46-c8f5-4644-83b7-520ba89d02c2';
DECLARE @Css3 UNIQUEIDENTIFIER = '5ce45307-e857-4991-a57e-586f9ed16b9f';
DECLARE @Css4 UNIQUEIDENTIFIER = '3134b72e-142c-4d51-a6ee-5a8c9b8504db';
DECLARE @Sass1 UNIQUEIDENTIFIER = '676e32e8-3ac8-4f58-b329-1b68327d5c02';
DECLARE @Sass2 UNIQUEIDENTIFIER = 'ac7a0b82-b636-4c87-8c46-5ed71800512e';

INSERT INTO [dbo].[Lessons] ([Id], [SectionId], [Title], [Description], [Slug], [VideoUrl], [Content], [PreviousId], [NextId], [DurationInMinutes], [CreatedDate], [CreatedBy], [LastModified], [LastModifiedBy], [IsDeleted], [DeletedAt])
VALUES 
(@Css1, @CssFundamentalsSection, 'CSS Syntax and Selectors', 'Learn CSS syntax, basic selectors, and how to apply styles', 'css-syntax-selectors', 'https://www.youtube.com/embed/dQw4w9WgXcQ', '<h2>CSS Basics</h2><p>...</p>', NULL, @Css2, 22, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
(@Css2, @CssFundamentalsSection, 'Box Model and Layout', 'Understanding the CSS box model and basic layout techniques', 'css-box-model-layout', 'https://www.youtube.com/embed/dQw4w9WgXcQ', '<h2>The Box Model</h2><p>...</p>', @Css1, NULL, 28, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
(@Css3, @CssAdvancedSection, 'Flexbox Layout System', 'Master CSS Flexbox for responsive layouts', 'css-flexbox-layout', 'https://www.youtube.com/embed/dQw4w9WgXcQ', '<h2>Flexbox Fundamentals</h2><p>...</p>', NULL, @Css4, 32, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
(@Css4, @CssAdvancedSection, 'CSS Grid Layout', 'Learn CSS Grid for two-dimensional layouts', 'css-grid-layout', 'https://www.youtube.com/embed/dQw4w9WgXcQ', '<h2>CSS Grid System</h2><p>...</p>', @Css3, NULL, 38, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
(@Sass1, @SassSection, 'Introduction to SASS', 'Learn SASS preprocessing and its advantages', 'introduction-to-sass', 'https://www.youtube.com/embed/dQw4w9WgXcQ', '<h2>What is SASS?</h2><p>...</p>', NULL, @Sass2, 26, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
(@Sass2, @SassSection, 'SASS Variables and Mixins', 'Using variables, mixins, and functions in SASS', 'sass-variables-mixins', 'https://www.youtube.com/embed/dQw4w9WgXcQ', '<h2>SASS Features</h2><p>...</p>', @Sass1, NULL, 34, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL);


-- ===== Vue Lessons =====
DECLARE @Vue1 UNIQUEIDENTIFIER = '40fd8ad4-10ec-4268-9c78-e9a61c96de35';
DECLARE @Vue2 UNIQUEIDENTIFIER = 'b9332b01-f7e2-407b-93f2-340f4e05baf5';
DECLARE @Vue3 UNIQUEIDENTIFIER = '2cc30146-cf9d-4a29-851f-ff9c08d9067e';
DECLARE @Vue4 UNIQUEIDENTIFIER = 'e3b6f68c-39dc-4a75-9772-8be394453cb8';
DECLARE @Vue5 UNIQUEIDENTIFIER = 'ae623ed3-31c3-496f-b01b-44a57ee285b3';
DECLARE @Vue6 UNIQUEIDENTIFIER = '2991f442-ef56-4b2c-9014-5db370e0627f';

INSERT INTO [dbo].[Lessons] ([Id], [SectionId], [Title], [Description], [Slug], [VideoUrl], [Content], [PreviousId], [NextId], [DurationInMinutes], [CreatedDate], [CreatedBy], [LastModified], [LastModifiedBy], [IsDeleted], [DeletedAt])
VALUES 
(@Vue1, @VueBasicsSection, 'Introduction to Vue.js', 'Getting started with Vue.js framework', 'introduction-to-vue', 'https://www.youtube.com/embed/dQw4w9WgXcQ', '<h2>What is Vue.js?</h2><p>...</p>', NULL, @Vue2, 24, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
(@Vue2, @VueBasicsSection, 'Vue Template Syntax', 'Learn Vue template syntax and directives', 'vue-template-syntax', 'https://www.youtube.com/embed/dQw4w9WgXcQ', '<h2>Template Syntax</h2><p>...</p>', @Vue1, NULL, 29, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
(@Vue3, @VueComponentsSection, 'Vue Components Basics', 'Creating and using Vue components', 'vue-components-basics', 'https://www.youtube.com/embed/dQw4w9WgXcQ', '<h2>Vue Components</h2><p>...</p>', NULL, @Vue4, 31, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
(@Vue4, @VueComponentsSection, 'Props and Events', 'Component communication with props and events', 'vue-props-events', 'https://www.youtube.com/embed/dQw4w9WgXcQ', '<h2>Component Communication</h2><p>...</p>', @Vue3, NULL, 27, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
(@Vue5, @VueRouterSection, 'Vue Router Setup', 'Setting up routing in Vue applications', 'vue-router-setup', 'https://www.youtube.com/embed/dQw4w9WgXcQ', '<h2>Vue Router</h2><p>...</p>', NULL, @Vue6, 23, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
(@Vue6, @VueRouterSection, 'Vuex State Management', 'Managing application state with Vuex', 'vuex-state-management', 'https://www.youtube.com/embed/dQw4w9WgXcQ', '<h2>Vuex Store</h2><p>...</p>', @Vue5, NULL, 36, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL);


-- ===== JavaScript Lessons =====
DECLARE @Js1 UNIQUEIDENTIFIER = 'ef531f58-91ec-4905-b3f2-d27870ae8ae8';
DECLARE @Js2 UNIQUEIDENTIFIER = '4c28fdcb-119e-4b15-923e-548fce96a449';
DECLARE @Js3 UNIQUEIDENTIFIER = '1fbc22ae-c650-4663-9156-519ee37ef1d7';
DECLARE @Js4 UNIQUEIDENTIFIER = 'fa1dd185-677f-4a31-b3d2-f39a9c58c1d4';
DECLARE @Js5 UNIQUEIDENTIFIER = 'f36fa4dc-0f0a-4648-84fc-c2de3e470183';
DECLARE @Js6 UNIQUEIDENTIFIER = '3255f3c4-302c-4434-8e79-199f5fd3c5bc';
DECLARE @Js7 UNIQUEIDENTIFIER = 'd1776c35-d548-4c0d-8fe4-b5a3cf83a89c';
DECLARE @Js8 UNIQUEIDENTIFIER = '82b169c6-9fa4-40f4-b296-3c66c7c4a5a4';

INSERT INTO [dbo].[Lessons] ([Id], [SectionId], [Title], [Description], [Slug], [VideoUrl], [Content], [PreviousId], [NextId], [DurationInMinutes], [CreatedDate], [CreatedBy], [LastModified], [LastModifiedBy], [IsDeleted], [DeletedAt])
VALUES 
(@Js1, @JsFundamentalsSection, 'JavaScript Variables and Functions', 'Learn JavaScript basics: variables, data types, and functions', 'js-variables-functions', 'https://www.youtube.com/embed/dQw4w9WgXcQ', '<h2>JavaScript Fundamentals</h2><p>...</p>', NULL, @Js2, 33, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
(@Js2, @JsFundamentalsSection, 'Objects and Arrays', 'Working with JavaScript objects and arrays', 'js-objects-arrays', 'https://www.youtube.com/embed/dQw4w9WgXcQ', '<h2>Data Structures</h2><p>...</p>', @Js1, NULL, 28, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
(@Js3, @JsDomSection, 'DOM Manipulation Basics', 'Selecting and modifying DOM elements', 'js-dom-manipulation', 'https://www.youtube.com/embed/dQw4w9WgXcQ', '<h2>DOM Manipulation</h2><p>...</p>', NULL, @Js4, 30, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
(@Js4, @JsDomSection, 'Event Handling', 'Handling user interactions with event listeners', 'js-event-handling', 'https://www.youtube.com/embed/dQw4w9WgXcQ', '<h2>JavaScript Events</h2><p>...</p>', @Js3, NULL, 26, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
(@Js5, @JsAsyncSection, 'Promises and Async/Await', 'Understanding asynchronous JavaScript with Promises', 'js-promises-async-await', 'https://www.youtube.com/embed/dQw4w9WgXcQ', '<h2>Async JS</h2><p>...</p>', NULL, @Js6, 35, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
(@Js6, @JsAsyncSection, 'Fetch API and AJAX', 'Making HTTP requests with the Fetch API', 'js-fetch-api-ajax', 'https://www.youtube.com/embed/dQw4w9WgXcQ', '<h2>HTTP Requests</h2><p>...</p>', @Js5, NULL, 32, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
(@Js7, @JsNodeSection, 'Introduction to Node.js', 'Getting started with server-side JavaScript', 'introduction-to-nodejs', 'https://www.youtube.com/embed/dQw4w9WgXcQ', '<h2>Node.js Basics</h2><p>...</p>', NULL, @Js8, 29, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
(@Js8, @JsNodeSection, 'Express.js Framework', 'Building web servers with Express.js', 'expressjs-framework', 'https://www.youtube.com/embed/dQw4w9WgXcQ', '<h2>Express.js</h2><p>...</p>', @Js7, NULL, 41, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL);


-- Insert Quizzes (4 quizzes)
INSERT INTO [dbo].[Quizzes] ([Id], [Title], [Description], [TimeLimit], [TotalQuestion], [PassingScore], [SectionId], [CreatedDate], [CreatedBy], [LastModified], [LastModifiedBy])
VALUES 
    ('60ef150b-7052-47dc-b028-922f0ea1a79e', 'React Fundamentals Quiz', 'Test your knowledge of React basics including components, JSX, and props', 15, 5, 8, @ReactBasicsSection, @StaticDate, @AdminId, @StaticDate, @AdminId),
    ('23621125-045f-43f9-b991-a6cb7d6c4213', 'Python Basics Assessment', 'Evaluate your understanding of Python syntax, variables, and control structures', 20, 8, 8, @PythonBasicsSection, @StaticDate, @AdminId, @StaticDate, @AdminId),
    ('a1ca5004-717b-48eb-9e09-6065c7c66262', 'Flutter Setup and First App Quiz', 'Check your comprehension of Flutter development environment and basic app creation', 10, 4, 8, @FlutterBasicsSection, @StaticDate, @AdminId, @StaticDate, @AdminId),
	('4180f445-65c3-4ca2-ac5f-fea184fad54b', 'Flutter Empty Quiz', 'This quiz has no questions intentionally', 10, 0, 0, @FlutterBuildingSection, @StaticDate, @AdminId, @StaticDate, @AdminId);

-- Get quiz IDs for questions
DECLARE @ReactQuizId UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Quizzes WHERE Title = 'React Fundamentals Quiz');
DECLARE @PythonQuizId UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Quizzes WHERE Title = 'Python Basics Assessment');
DECLARE @FlutterQuizId UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Quizzes WHERE Title = 'Flutter Setup and First App Quiz');

-- Insert Quiz Questions for React Quiz
INSERT INTO [dbo].[QuizQuestions] ([Id], [QuizId], [Question], [Points])
VALUES 
    ('2f8d7fae-1aa3-4f86-9db9-ff7f7f273130', @ReactQuizId, 'What is JSX in React?', 2),
    ('03aea975-2e43-4eef-a6d6-f750db12d43a', @ReactQuizId, 'Which method is used to render a React component?', 2),
    ('2faae5ec-9d25-4d16-b0fa-b2d5ebf43a64', @ReactQuizId, 'What are props in React?', 2),
    ('7112d7b3-1d0f-4c0f-a896-ad7d9aa488a6', @ReactQuizId, 'How do you create a functional component in React?', 3),
    ('a255ad14-f995-428a-b132-ed7fc3e212e1', @ReactQuizId, 'What is the virtual DOM?', 3);

-- Insert Quiz Questions for Python Quiz
INSERT INTO [dbo].[QuizQuestions] ([Id], [QuizId], [Question], [Points])
VALUES 
    ('829e5b1d-4e01-462f-adf4-3de5dfd77033', @PythonQuizId, 'Which of the following is a valid Python variable name?', 1),
    ('83b4e695-d995-47b1-8c7f-172ef2b11b03', @PythonQuizId, 'What is the output of print(type([1, 2, 3]))?', 2),
    ('6ff6d6a7-f416-46bc-85b5-c685f4ffa0e7', @PythonQuizId, 'How do you create a for loop in Python?', 2),
    ('e6d79814-d637-4145-9db6-4f43805f3391', @PythonQuizId, 'What is the difference between a list and a tuple?', 3),
    ('04505e0b-2e42-4068-9932-3f43ea898900', @PythonQuizId, 'How do you define a function in Python?', 2),
    ('19e0aef7-ffa3-40d9-9312-e9146a1f119b', @PythonQuizId, 'What is list comprehension?', 3),
    ('bfe996a6-2695-4133-bb64-646fe21dabc1', @PythonQuizId, 'How do you handle exceptions in Python?', 3),
    ('b6c4e225-d053-44f5-9dc8-66a023e84b3a', @PythonQuizId, 'What is the purpose of the __init__ method?', 2);

-- Insert Quiz Questions for Flutter Quiz
INSERT INTO [dbo].[QuizQuestions] ([Id], [QuizId], [Question], [Points])
VALUES 
    ('02097786-e9e1-41b7-a087-654da7d4a67c', @FlutterQuizId, 'What programming language is used to develop Flutter apps?', 2),
    ('9ec81fd4-5c5d-4d70-8d99-ee709a469beb', @FlutterQuizId, 'Which command creates a new Flutter project?', 2),
    ('04bfccf4-03b6-4071-993e-8d6a99f23588', @FlutterQuizId, 'What is a Widget in Flutter?', 3),
    ('012b3b1d-fa11-4ecc-b16b-273bcf254056', @FlutterQuizId, 'Which platforms can Flutter apps run on?', 3);

-- Get some question IDs for answers
DECLARE @ReactQ1 UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM QuizQuestions WHERE Question = 'What is JSX in React?');
DECLARE @ReactQ2 UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM QuizQuestions WHERE Question = 'Which method is used to render a React component?');
DECLARE @ReactQ3 UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM QuizQuestions WHERE Question = 'What are props in React?');
DECLARE @ReactQ4 UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM QuizQuestions WHERE Question = 'How do you create a functional component in React?');
DECLARE @ReactQ5 UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM QuizQuestions WHERE Question = 'What is the virtual DOM?');

DECLARE @PythonQ1 UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM QuizQuestions WHERE Question = 'Which of the following is a valid Python variable name?');
DECLARE @PythonQ2 UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM QuizQuestions WHERE Question = 'What is the output of print(type([1, 2, 3]))?');

DECLARE @FlutterQ1 UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM QuizQuestions WHERE Question = 'What programming language is used to develop Flutter apps?');
DECLARE @FlutterQ2 UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM QuizQuestions WHERE Question = 'Which command creates a new Flutter project?');

-- Insert Quiz Answers
INSERT INTO [dbo].[QuizAnswers] ([Id], [QuestionId], [AnswerText], [IsCorrect])
VALUES 
    -- React Quiz Answers
    ('44bdc8dd-0043-4240-ae0c-4cb6f6ff3dfb', @ReactQ1, 'A syntax extension for JavaScript that allows writing HTML-like code', 1),
    ('644e806f-ec92-4996-8141-793519d1ce16', @ReactQ1, 'A new programming language created by Facebook', 0),
    ('6e93c374-77c3-4779-b081-e74f7ea698d9', @ReactQ1, 'A CSS framework for styling React components', 0),
    ('96d693af-dd75-4dd8-b63d-ff7bcf526f32', @ReactQ1, 'A database query language', 0),
    
    ('1bb40e16-3c43-4f60-8208-fda33fdb2861', @ReactQ2, 'ReactDOM.render()', 1),
    ('cc504f04-1991-45ff-9438-77d5ef3e760f', @ReactQ2, 'React.render()', 0),
    ('f97dae52-dcfe-40e3-98f5-ef26f1206214', @ReactQ2, 'component.render()', 0),
    ('f3f7d215-4edd-490b-a2b6-5574ec57e91e', @ReactQ2, 'render.component()', 0),

	('fb89967b-43f3-4de8-b467-6d6469256d08', @ReactQ3, 'Props are React lifecycle methods.', 0),
	('44ba793b-c482-4b81-a137-ceda188311b2', @ReactQ3, 'Props control state within a component.', 0),
	('063771ac-1e1a-4c0f-9615-53a4524ee465', @ReactQ3, 'Props store JSX in virtual DOM.', 0),
	('e29c88fd-f151-4245-8458-b03c28a77ded', @ReactQ3, 'Props are inputs to components that allow data to be passed from parent to child.', 1),

	('dbc614f1-5073-4a73-bd6e-34d70e52d2a3', @ReactQ4, 'class MyComponent extends React.Component', 0),
	('db98b9ac-1c53-4dc1-a86e-5e300a4862b3', @ReactQ4, 'function MyComponent()', 1),
	('03ce0b8f-0a21-444c-a0e6-7e54bab9b2f7', @ReactQ4, 'MyComponent without definition', 0),
	('3180a4b8-233d-4870-8cfd-df7ad533ced4', @ReactQ4, 'ReactDOMrender()', 0),

	('9ad17cf3-9046-4480-9cb1-b6fa57955017', @ReactQ5, 'A component that handles user interaction in React.', 0),
	('e56e1a77-77e6-4668-846e-2a17c698268f', @ReactQ5, 'A real DOM node in the browser.', 0),
	('9b24a589-3bda-4749-b410-5cc1bb7b9de5', @ReactQ5, 'A lightweight in-memory representation of the actual DOM used for efficient updates.', 1),
	('6f4e00a2-7cc7-4d5f-be8f-52c00e64d9c1', @ReactQ5, 'A plugin required to render JSX.', 0),
    
    -- Python Quiz Answers
    ('08ed6038-dce4-474f-9637-d0b06d12f54f', @PythonQ1, 'my_variable', 1),
    ('72a48d20-3d53-40f5-b7bf-8292dc8fe6bb', @PythonQ1, '2variable', 0),
    ('0635a854-b27b-4844-ad55-cb4d6b5220f3', @PythonQ1, 'class', 0),
    ('6506bede-9974-4557-b475-216f58f6e768', @PythonQ1, 'my-variable', 0),

    ('b67d0c7d-d992-4c0a-97fd-e6ccf3dbd117', @PythonQ2, '<class ''list''>', 1),
    ('3e261b9e-3233-4335-b8a8-fec52052a5b2', @PythonQ2, '<class ''array''>', 0),
    ('ce09114a-6759-49ca-b598-d7343a33dc73', @PythonQ2, '<class ''tuple''>', 0),
    ('1d73b020-768f-46d3-9b83-f32820a66684', @PythonQ2, '<class ''dict''>', 0),
    
    -- Flutter Quiz Answers
    ('bbe25c56-ad3c-49a6-b782-67ab3cc2398b', @FlutterQ1, 'Dart', 1),
    ('45e4b55c-3721-4f12-9db5-7f46477491b0', @FlutterQ1, 'Java', 0),
    ('c2326bfa-82dc-46d7-9cdb-08604baaba52', @FlutterQ1, 'Kotlin', 0),
    ('8b81361e-4114-4d31-ac16-3c3c05debbff', @FlutterQ1, 'Swift', 0),

    ('ddb778c5-96d8-4e37-af76-9216559fa2a3', @FlutterQ2, 'flutter create project_name', 1),
    ('cd257255-2a71-47e3-909c-4db5ff411366', @FlutterQ2, 'flutter new project_name', 0),
    ('90dbf11a-b4ec-4f76-a1b1-0c1f2a026283', @FlutterQ2, 'flutter init project_name', 0),
    ('e6c4d448-8a6b-4aa6-9a51-f02f72afcc64', @FlutterQ2, 'flutter start project_name', 0);

-- Get correct answer IDs
DECLARE @Q1CorrectAnswer UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM QuizAnswers WHERE QuestionId = @ReactQ1 AND IsCorrect = 1);
DECLARE @Q2CorrectAnswer UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM QuizAnswers WHERE QuestionId = @ReactQ2 AND IsCorrect = 1);
DECLARE @Q3CorrectAnswer UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM QuizAnswers WHERE QuestionId = @ReactQ3 AND IsCorrect = 1);
DECLARE @Q4CorrectAnswer UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM QuizAnswers WHERE QuestionId = @ReactQ4 AND IsCorrect = 1);
DECLARE @Q5CorrectAnswer UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM QuizAnswers WHERE QuestionId = @ReactQ5 AND IsCorrect = 1);

-- Get some incorrect answer IDs
DECLARE @Q1WrongAnswer UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM QuizAnswers WHERE QuestionId = @ReactQ1 AND IsCorrect = 0);
DECLARE @Q2WrongAnswer UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM QuizAnswers WHERE QuestionId = @ReactQ2 AND IsCorrect = 0);
DECLARE @Q3WrongAnswer UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM QuizAnswers WHERE QuestionId = @ReactQ3 AND IsCorrect = 0);
DECLARE @Q4WrongAnswer UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM QuizAnswers WHERE QuestionId = @ReactQ4 AND IsCorrect = 0);
DECLARE @Q5WrongAnswer UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM QuizAnswers WHERE QuestionId = @ReactQ5 AND IsCorrect = 0);


-- Insert Userquizz
-- Create UserQuiz attempts
DECLARE @UserQuiz1Id UNIQUEIDENTIFIER = 'a4ecc72a-0948-408c-8982-34390f097274';
DECLARE @UserQuiz2Id UNIQUEIDENTIFIER = '307e8f9c-7ee7-4842-b9e1-5df280a4b354';
DECLARE @UserQuiz3Id UNIQUEIDENTIFIER = '8a437263-3aaa-4ef9-9776-1acbc1e69c54';

-- Perfect score attempt by admin user
INSERT INTO UserQuizzes (Id, UserId, QuizId, Score, CorrectAnswers, IsPassed, StartedAt, CompletedAt, TimeSpentInSeconds)
VALUES (
    @UserQuiz1Id,
    @AdminId,
    @ReactQuizId,
    12, -- Perfect score (2+2+2+3+3)
    5,  -- All 5 questions correct
    1,  -- Passed
    @StaticDate,
    @StaticDate,
    600
);

-- Partial score attempt by admin user
INSERT INTO UserQuizzes (Id, UserId, QuizId, Score, CorrectAnswers, IsPassed, StartedAt, CompletedAt, TimeSpentInSeconds)
VALUES (
    @UserQuiz2Id,
    @AdminId,
    @ReactQuizId,
    7,  -- Partial score (2+2+0+3+0)
    3,  -- 3 out of 5 questions correct
    0,  -- Failed (assuming pass threshold is higher)
    @StaticDate,
    @StaticDate,
    600
);

-- In-progress attempt by admin user
INSERT INTO UserQuizzes (Id, UserId, QuizId, Score, CorrectAnswers, IsPassed, StartedAt, CompletedAt, TimeSpentInSeconds)
VALUES (
    @UserQuiz3Id,
    @AdminId,
    @ReactQuizId,
    0,   -- No score
    0,   -- No correct answers
    0,   -- Not passed
    @StaticDate,
	@StaticDate,
    600
);

-- Insert UserAnswerQuiz
-- Insert UserQuizAnswers for Perfect Score (Admin User)
INSERT INTO UserQuizAnswers (Id, UserQuizId, QuizAnswerId, IsCorrect, AnsweredAt)
VALUES 
    ('5182ad4f-261d-4646-a04c-c9913502cd9f', @UserQuiz1Id, @Q1CorrectAnswer, 1, DATEADD(SECOND, -115, @StaticDate)),
    ('963f2323-78d3-4ab8-8fcb-f418b15fe6a5', @UserQuiz1Id, @Q2CorrectAnswer, 1, DATEADD(SECOND, -110, @StaticDate)),
    ('022cc29e-e8b9-4c95-b4e6-c2195062f94b', @UserQuiz1Id, @Q3CorrectAnswer, 1, DATEADD(SECOND, -105, @StaticDate)),
    ('f143426a-84e8-40e2-9a78-dea454aa8753', @UserQuiz1Id, @Q4CorrectAnswer, 1, DATEADD(SECOND, -100, @StaticDate)),
    ('f26cb4df-b69b-462f-bdf1-9a01336e27ee', @UserQuiz1Id, @Q5CorrectAnswer, 1, DATEADD(SECOND, -95, @StaticDate));

-- Insert UserQuizAnswers for Partial Score (Admin User)
INSERT INTO UserQuizAnswers (Id, UserQuizId, QuizAnswerId, IsCorrect, AnsweredAt)
VALUES 
    ('e41f2577-5ed4-40cd-82f3-0373dd8dc852', @UserQuiz2Id, @Q1CorrectAnswer, 1, DATEADD(SECOND, -230, @StaticDate)),
    ('50c92aa1-40ad-4ecc-ba40-e9543b7f489e', @UserQuiz2Id, @Q2CorrectAnswer, 1, DATEADD(SECOND, -225, @StaticDate)),
    ('6ea93f7b-c7ac-4a8d-95fe-32edf2aef3aa', @UserQuiz2Id, @Q3WrongAnswer, 0, DATEADD(SECOND, -220, @StaticDate)),
    ('e5a43485-6662-4204-818a-d90e35058055', @UserQuiz2Id, @Q4CorrectAnswer, 1, DATEADD(SECOND, -215, @StaticDate)),
    ('7ef61e9f-8cbf-44eb-aa1e-8f6f6115180a', @UserQuiz2Id, @Q5WrongAnswer, 0, DATEADD(SECOND, -210, @StaticDate));

-- Insert UserQuizAnswers for Zero Score (Admin User)
INSERT INTO UserQuizAnswers (Id, UserQuizId, QuizAnswerId, IsCorrect, AnsweredAt)
VALUES 
    ('ca0764fa-f29e-477c-a314-b17760c6d82d', @UserQuiz3Id, @Q1WrongAnswer, 0, DATEADD(SECOND, -25, @StaticDate)),
    ('4ffa3494-75be-4e99-9437-100e0a615be6', @UserQuiz3Id, @Q2WrongAnswer, 0, DATEADD(SECOND, -20, @StaticDate)),
	('e4646a1d-ec9b-4f45-bf5b-9e80b469879a', @UserQuiz3Id, @Q3WrongAnswer, 0, DATEADD(SECOND, -19, @StaticDate)),
	('a044ddc5-4754-45f7-8388-eabffa01afaf', @UserQuiz3Id, @Q4WrongAnswer, 0, DATEADD(SECOND, -18, @StaticDate)),
	('2f09a302-c6f3-4592-bad3-26c6f6588dc0', @UserQuiz3Id, @Q5WrongAnswer, 0, DATEADD(SECOND, -17, @StaticDate));

-- Get some lesson IDs for materials
DECLARE @ReactIntroLesson UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Lessons WHERE Title = 'Introduction to React');
DECLARE @PythonVariablesLesson UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Lessons WHERE Title = 'Python Variables and Data Types');
DECLARE @FlutterSetupLesson UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Lessons WHERE Title = 'Flutter Installation and Setup');

-- Insert Lesson Materials
INSERT INTO [dbo].[LessonMaterials] ([Id], [LessonId], [Title], [Description], [FileUrl], [FileType], [CreatedDate], [CreatedBy], [LastModified], [LastModifiedBy])
VALUES 
    ('30a7c974-564c-4ad1-b315-ff3e0b2cbf75', @ReactIntroLesson, 'React Basics Cheat Sheet', 'Quick reference guide for React fundamentals', 'https://res.cloudinary.com/dkeit4nfl/raw/upload/v1750651482/lesson-materials/2f29d74d-a676-4f4f-a920-268ea85a256e/NET_Angular_-_JD_Freshers_qigvm4_wpfeqj.pdf', 'PDF', @StaticDate, @AdminId, @StaticDate, @AdminId),
    ('1182a923-f164-4a99-8ab9-9f78cd184fd6', @ReactIntroLesson, 'Sample React Code', 'Example code files for the React introduction lesson', 'https://res.cloudinary.com/dkeit4nfl/raw/upload/v1750661734/lesson-materials/21b65903-fb2b-43e8-9638-452c7b4221e5/VN02824506403-28-07-2024-ETRF_vsmhpg_zojclj.pdf', 'ZIP', @StaticDate, @AdminId, @StaticDate, @AdminId),
    ('1a79a631-9b90-4605-a3f3-e492fdd2b610', @ReactIntroLesson, 'React Official Documentation', 'Link to official React documentation', 'https://res.cloudinary.com/dkeit4nfl/raw/upload/v1750400905/lesson-materials/7cebed0e-c531-444d-950f-19155e2c2544/Assignment_Template_-_Session_2_dbaett.docx', 'URL', @StaticDate, @AdminId, @StaticDate, @AdminId),

    ('292257d9-8406-4498-83ea-3518c0f0896a', @PythonVariablesLesson, 'Python Data Types Reference', 'Comprehensive guide to Python data types', 'https://res.cloudinary.com/dkeit4nfl/raw/upload/v1750748361/lesson-materials/ffa85d3f-2b31-4003-80ef-db0268851705/CuongPC10_FresherCV_aw0vh1.pdf', 'PDF', @StaticDate, @AdminId, @StaticDate, @AdminId),
    ('385a060b-ab97-4e21-bc2d-d73ae7b70097', @PythonVariablesLesson, 'Practice Exercises', 'Hands-on exercises for Python variables', 'https://example.com/materials/python-exercises.py', 'PY', @StaticDate, @AdminId, @StaticDate, @AdminId),
    ('e1aea1c7-504e-48f0-a0bf-7043891414e9', @PythonVariablesLesson, 'Python Interactive Notebook', 'Jupyter notebook with examples', 'https://example.com/materials/python-variables.ipynb', 'IPYNB', @StaticDate, @AdminId, @StaticDate, @AdminId),

    ('c6db7e4c-c10f-4709-af3e-abca41a95a60', @FlutterSetupLesson, 'Flutter Installation Guide', 'Step-by-step installation instructions', 'https://example.com/materials/flutter-setup-guide.pdf', 'PDF', @StaticDate, @AdminId, @StaticDate, @AdminId),
    ('a0f9c8ad-dc48-4e28-a6d3-5cfb286c5aa3', @FlutterSetupLesson, 'IDE Configuration Files', 'Configuration files for VS Code and Android Studio', 'https://example.com/materials/flutter-ide-config.zip', 'ZIP', @StaticDate, @AdminId, @StaticDate, @AdminId),
    ('d1f49fff-fcaf-486e-8628-7e8ab733f2c6', @FlutterSetupLesson, 'Flutter Doctor Troubleshooting', 'Common issues and solutions for Flutter setup', 'https://example.com/materials/flutter-troubleshooting.md', 'MD', @StaticDate, @AdminId, @StaticDate, @AdminId),
    ('a5824513-7b2a-4cd4-b2f4-299df2abb446', @FlutterSetupLesson, 'Development Environment Checklist', 'Checklist to verify proper Flutter installation', 'https://example.com/materials/flutter-checklist.pdf', 'PDF', @StaticDate, @AdminId, @StaticDate, @AdminId);

-- Get some tag IDs for course-tag relationships
DECLARE @JavaScriptTag UNIQUEIDENTIFIER = (SELECT Id FROM Tags WHERE Name = 'JavaScript');
DECLARE @VueTag UNIQUEIDENTIFIER = (SELECT Id FROM Tags WHERE Name = 'Vue.js');
DECLARE @NodeTag UNIQUEIDENTIFIER = (SELECT Id FROM Tags WHERE Name = 'Node.js');
DECLARE @MongotTag UNIQUEIDENTIFIER = (SELECT Id FROM Tags WHERE Name = 'MongoDB');
DECLARE @FigmaTag UNIQUEIDENTIFIER = (SELECT Id FROM Tags WHERE Name = 'Figma');
DECLARE @ReactTag UNIQUEIDENTIFIER = (SELECT Id FROM Tags WHERE Name = 'React');
DECLARE @PythonTag UNIQUEIDENTIFIER = (SELECT Id FROM Tags WHERE Name = 'Python');
DECLARE @MLTag UNIQUEIDENTIFIER = (SELECT Id FROM Tags WHERE Name = 'Machine Learning');
DECLARE @FlutterTag UNIQUEIDENTIFIER = (SELECT Id FROM Tags WHERE Name = 'Flutter');
DECLARE @CSSTag UNIQUEIDENTIFIER = (SELECT Id FROM Tags WHERE Name = 'CSS');
DECLARE @SEOTag UNIQUEIDENTIFIER = (SELECT Id FROM Tags WHERE Name = 'SEO');
DECLARE @APITag UNIQUEIDENTIFIER = (SELECT Id FROM Tags WHERE Name = 'API');

-- Insert Course-Tag relationships
INSERT INTO [dbo].[CourseTags] ([CoursesId], [TagsId])
VALUES 
    -- React Course tags
    (@ReactCourseId, @JavaScriptTag),
    (@ReactCourseId, @ReactTag),
    (@ReactCourseId, @APITag),
    
    -- Python Course tags
    (@PythonCourseId, @PythonTag),
    (@PythonCourseId, @MLTag),
    
    -- Flutter Course tags
    (@FlutterCourseId, @FlutterTag),
    (@FlutterCourseId, @APITag);


INSERT INTO [dbo].[CourseTags] ([CoursesId], [TagsId])
VALUES 
    -- Full Stack Course tags
    (@FullStackCourseId, @JavaScriptTag),
    (@FullStackCourseId, @ReactTag),
    (@FullStackCourseId, @APITag),
    
    -- SEO Course tags
    (@SEOCourseId, @SEOTag);

-- Add tags for Vue.js Course
INSERT INTO [dbo].[CourseTags] ([CoursesId], [TagsId])
VALUES
    (@VueCourseId, @JavaScriptTag), -- JavaScript
    (@VueCourseId, @VueTag), -- Vue.js
    (@VueCourseId, @APITag); -- API

-- Add tags for JavaScript Full Stack Bootcamp
INSERT INTO [dbo].[CourseTags] ([CoursesId], [TagsId])
VALUES
    (@JsCourseId, @JavaScriptTag), -- JavaScript
    (@JsCourseId, @CSSTag), -- CSS
    (@JsCourseId, @NodeTag), -- Node.js
    (@JsCourseId, @MongotTag); -- MongoDB

-- Add tags for CSS Course
INSERT INTO [dbo].[CourseTags] ([CoursesId], [TagsId])
VALUES
    (@CssCourseId, @CSSTag), -- CSS
    (@CssCourseId, @FigmaTag), -- Figma
    (@CssCourseId, @ReactTag); -- React 

PRINT 'Data insertion completed successfully!';
PRINT 'Inserted:';
PRINT '- 20 Categories';
PRINT '- 40 Tags'; 
PRINT '- 3 Contacts';
PRINT '- 26 Courses with detailed descriptions';
PRINT '- Multiple Sections for 26 courses';
PRINT '- Sample Lessons for 26 courses';
PRINT '- 3 Quizzes with Questions and Answers';
PRINT '- 3 UserQuiz attempts (1 perfect score, 1 partial score, 1 zero)';
PRINT '- Lesson Materials';
PRINT '- Course-Tag relationships';