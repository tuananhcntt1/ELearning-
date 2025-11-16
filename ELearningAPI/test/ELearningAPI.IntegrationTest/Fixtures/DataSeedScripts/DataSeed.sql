Go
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

-- Insert Categories (4 categories)
INSERT INTO [dbo].[Categories] ([Id], [Name], [Slug], [CreatedDate], [CreatedBy], [LastModified], [LastModifiedBy], [IsDeleted], [DeletedAt])
VALUES 
    ('37ecf9ff-4879-45a1-afe8-8118f2db4a92', 'Web Development', 'web-development-283783', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('83d093fc-66ec-4b34-9db2-0f29cbae37a5', 'Data Science', 'data-science-383726', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('7f2613c2-b33f-40a4-8018-53c8d60e7450', 'Mobile Development', 'mobile-development-484848', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('45342056-ff9b-4b91-92da-af474da68598', 'Digital Marketing', 'digital-marketing-282828', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL);

-- Insert Tags (8 tags)
INSERT INTO [dbo].[Tags] ([Id], [Name], [Slug], [CreatedDate], [CreatedBy], [LastModified], [LastModifiedBy], [IsDeleted], [DeletedAt])
VALUES 
    ('a6232167-8795-4426-8f28-2aa091bf8481', 'JavaScript', 'javascript-442313', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('ce0cb191-633c-4e0a-8096-71c003b0f258', 'React', 'react-562432', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('dec8b146-ab43-4b55-9de2-3ffdd020dd23', 'Python', 'python-282729', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('640d6dc7-f7df-4b52-8b26-91507b831e68', 'Machine Learning', 'machine-learning-292827', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('47a98871-fb7b-4301-ba59-757fa841f863', 'Flutter', 'flutter-282626', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('dc71ff34-14c9-4710-ac0b-3154bbf86034', 'SEO', 'seo-182628', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('90ee1965-b5a2-492d-801e-cdd9be2982f6', 'API', 'api-291631', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('4f1d2ee4-c8a9-4beb-abe4-62cf5bb07cf3', 'CSS', 'css-183681', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL);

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

-- Insert Courses (15 courses with detailed descriptions)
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
      <p>📱 Social Media Dashboard<br/>
      🛒 E-commerce Platform<br/>
      📊 Analytics Dashboard<br/>
      🎵 Music Streaming App<br/>
      💼 Portfolio Website</p>', 
     'Master React with hands-on projects and real-world applications', 
     'complete-react-developer-course', 
     'https://images.unsplash.com/photo-1633356122544-f134324a6cee?w=800&h=450&fit=crop', 
     @AdminId, @WebDevCategoryId, 45, 'Intermediate', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 2),

    ('45b55cd1-cd86-4b38-9eb4-d82276c347af', 'Python for Data Science Masterclass', 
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
      <p>🏠 <strong>House Price Prediction:</strong> Build a regression model<br/>
      📈 <strong>Stock Market Analysis:</strong> Time series forecasting<br/>
      🔍 <strong>Customer Segmentation:</strong> Clustering algorithms<br/>
      🧠 <strong>Sentiment Analysis:</strong> NLP with real Twitter data</p>
      <p><em>Perfect for aspiring data scientists, analysts, and anyone interested in making data-driven decisions.</em></p>', 
     'Learn Python for data analysis, visualization, and machine learning', 
     'python-data-science-masterclass', 
     'https://images.unsplash.com/photo-1551288049-bebda4e38f71?w=800&h=450&fit=crop', 
     @AdminId, @DataScienceCategoryId, 60, 'Beginner', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 2),

    ('b33a8260-073c-46a6-b907-c2dc327a91a5', 'Flutter Mobile App Development', 
     '<h2>Build Beautiful Cross-Platform Apps</h2>
      <p>Master Flutter and Dart to create stunning mobile applications for both iOS and Android:</p>
      <ul>
        <li><strong>Flutter Fundamentals:</strong> Widgets, Layouts, and Navigation</li>
        <li><strong>State Management:</strong> Provider, Bloc, and Riverpod</li>
        <li><strong>Backend Integration:</strong> REST APIs, GraphQL, and Firebase</li>
        <li><strong>Native Features:</strong> Camera, GPS, Push Notifications</li>
        <li><strong>App Store Deployment:</strong> Publishing to Google Play and App Store</li>
      </ul>
      <h3>🚀 Apps You''ll Create:</h3>
      <p>📱 Social Media App with real-time chat<br/>
      🏪 E-commerce app with payment integration<br/>
      🌤️ Weather app with location services<br/>
      📝 Task management app with offline support</p>
      <div style="background-color: #f0f8ff; padding: 15px; border-left: 4px solid #007acc; margin: 20px 0;">
        <strong>💡 Pro Tip:</strong> By the end of this course, you''ll have 4 published apps in your portfolio!
      </div>', 
     'Create cross-platform mobile apps with Flutter and Dart', 
     'flutter-mobile-app-development', 
     'https://images.unsplash.com/photo-1512941937669-90a1b58e7e9c?w=800&h=450&fit=crop', 
     @AdminId, @MobileCategoryId, 40, 'Intermediate', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 2),

    ('46f9179f-0ebb-429d-be64-bff49c7f62f5', 'Digital Marketing Strategy 2024', 
     '<h2>Master Modern Digital Marketing</h2>
      <p>Stay ahead of the curve with the latest digital marketing strategies and tools:</p>
      <ul>
        <li><strong>SEO Mastery:</strong> On-page, Off-page, and Technical SEO</li>
        <li><strong>Social Media Marketing:</strong> Instagram, TikTok, LinkedIn strategies</li>
        <li><strong>PPC Advertising:</strong> Google Ads, Facebook Ads, and optimization</li>
        <li><strong>Content Marketing:</strong> Storytelling, video content, and copywriting</li>
        <li><strong>Analytics & Tracking:</strong> Google Analytics 4, conversion tracking</li>
      </ul>
      <h3>🎯 Campaign Types You''ll Master:</h3>
      <p>📱 Social media campaigns that go viral<br/>
      🔍 SEO strategies that rank #1 on Google<br/>
      💰 PPC campaigns with 300%+ ROI<br/>
      📧 Email sequences that convert at 25%+</p>
      <blockquote style="background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; padding: 20px; border-radius: 10px;">
        <p><strong>"This course helped me increase my client''s revenue by 400% in just 6 months!"</strong><br/>
        - Marketing Manager, Tech Startup</p>
      </blockquote>', 
     'Learn modern digital marketing strategies that actually work', 
     'digital-marketing-strategy-2024', 
     'https://images.unsplash.com/photo-1460925895917-afdab827c52f?w=800&h=450&fit=crop', 
     @AdminId, @MarketingCategoryId, 30, 'Beginner', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 0),

    ('ecc36d01-ad82-4939-81a1-a83473bc1fb3', 'Full Stack JavaScript Development', 
     '<h2>Become a Complete JavaScript Developer</h2>
      <p>Master both frontend and backend development with JavaScript and Node.js:</p>
      <ul>
        <li><strong>Frontend:</strong> HTML5, CSS3, JavaScript ES6+, React</li>
        <li><strong>Backend:</strong> Node.js, Express.js, MongoDB, PostgreSQL</li>
        <li><strong>DevOps:</strong> Docker, AWS, CI/CD pipelines</li>
        <li><strong>Testing:</strong> Unit tests, integration tests, TDD</li>
        <li><strong>Security:</strong> Authentication, authorization, best practices</li>
      </ul>
      <p><strong>🛠️ Technology Stack:</strong> MERN (MongoDB, Express, React, Node.js)</p>', 
     'Master full-stack development with JavaScript, React, and Node.js', 
     'full-stack-javascript-development', 
     'https://images.unsplash.com/photo-1627398242454-45a1465c2479?w=800&h=450&fit=crop', 
     @AdminId, @WebDevCategoryId, 70, 'Advanced', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 0),

    ('566e6aab-875e-4545-a080-a374939fe8e3', 'Machine Learning with Python', 
     '<h2>AI and Machine Learning Fundamentals</h2>
      <p>Build intelligent systems with Python and cutting-edge ML algorithms:</p>
      <ul>
        <li><strong>Supervised Learning:</strong> Regression, Classification, Decision Trees</li>
        <li><strong>Unsupervised Learning:</strong> Clustering, Dimensionality Reduction</li>
        <li><strong>Deep Learning:</strong> Neural Networks, CNN, RNN</li>
        <li><strong>Natural Language Processing:</strong> Text analysis, sentiment analysis</li>
        <li><strong>Computer Vision:</strong> Image recognition, object detection</li>
      </ul>
      <p>🤖 <strong>AI Projects:</strong> Chatbot, Image classifier, Recommendation system</p>', 
     'Build AI-powered applications with machine learning algorithms', 
     'machine-learning-python', 
     'https://images.unsplash.com/photo-1555949963-aa79dcee981c?w=800&h=450&fit=crop', 
     @AdminId, @DataScienceCategoryId, 55, 'Advanced', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 0),

    ('cd754bad-ec9d-444d-8206-446afc5c58bd', 'iOS App Development with Swift', 
     '<h2>Create Native iOS Applications</h2>
      <p>Learn Swift and iOS development to build professional iPhone and iPad apps:</p>
      <ul>
        <li><strong>Swift Programming:</strong> Syntax, optionals, closures, protocols</li>
        <li><strong>UIKit & SwiftUI:</strong> Interface design and user experience</li>
        <li><strong>Core Data:</strong> Local data storage and management</li>
        <li><strong>Networking:</strong> REST APIs, URLSession, async/await</li>
        <li><strong>App Store:</strong> Publishing, monetization, analytics</li>
      </ul>
      <p>📱 <strong>Apps Built:</strong> Weather app, Social network, Photo editor, Game</p>', 
     'Develop native iOS apps using Swift and Xcode', 
     'ios-app-development-swift', 
     'https://images.unsplash.com/photo-1621839673705-6617adf9e890?w=800&h=450&fit=crop', 
     @AdminId, @MobileCategoryId, 50, 'Intermediate', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 0),

    ('39045082-7a50-4299-baca-a9a7d42c5a01', 'Advanced CSS and Responsive Design', 
     '<h2>Master Modern CSS Techniques</h2>
      <p>Create stunning, responsive websites with advanced CSS:</p>
      <ul>
        <li><strong>CSS Grid & Flexbox:</strong> Modern layout techniques</li>
        <li><strong>CSS Animations:</strong> Keyframes, transitions, transforms</li>
        <li><strong>Responsive Design:</strong> Mobile-first approach, breakpoints</li>
        <li><strong>CSS Preprocessors:</strong> Sass, Less, PostCSS</li>
        <li><strong>CSS Architecture:</strong> BEM, SMACSS, CSS-in-JS</li>
      </ul>
      <p>🎨 <strong>Projects:</strong> Portfolio website, Landing pages, CSS animations showcase</p>', 
     'Master advanced CSS techniques for beautiful, responsive websites', 
     'advanced-css-responsive-design', 
     'https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=800&h=450&fit=crop', 
     @AdminId, @WebDevCategoryId, 25, 'Intermediate', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 0),

    ('7032f2bb-5806-489d-9c8c-a81c95b1b8d9', 'Data Visualization with D3.js', 
     '<h2>Create Interactive Data Visualizations</h2>
      <p>Master D3.js to build stunning, interactive charts and visualizations:</p>
      <ul>
        <li><strong>D3 Fundamentals:</strong> Selections, data binding, scales</li>
        <li><strong>Chart Types:</strong> Bar charts, line charts, scatter plots, maps</li>
        <li><strong>Interactivity:</strong> Hover effects, animations, brushing</li>
        <li><strong>Real-time Data:</strong> Live updates, streaming data</li>
        <li><strong>Dashboard Creation:</strong> Multi-chart dashboards</li>
      </ul>
      <p>📊 <strong>Visualizations:</strong> Interactive maps, Real-time dashboards, Data stories</p>', 
     'Build interactive data visualizations with D3.js and JavaScript', 
     'data-visualization-d3js', 
     'https://images.unsplash.com/photo-1551288049-bebda4e38f71?w=800&h=450&fit=crop', 
     @AdminId, @DataScienceCategoryId, 35, 'Advanced', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 0),

    ('8712eee7-66f6-4e3b-a125-ee415e91d2ad', 'Android Development with Kotlin', 
     '<h2>Build Modern Android Apps</h2>
      <p>Learn Kotlin and Android development to create professional mobile applications:</p>
      <ul>
        <li><strong>Kotlin Programming:</strong> Modern syntax, null safety, coroutines</li>
        <li><strong>Android Architecture:</strong> MVVM, Clean Architecture, Jetpack</li>
        <li><strong>UI Development:</strong> Jetpack Compose, Material Design</li>
        <li><strong>Data Management:</strong> Room database, Retrofit, Dagger Hilt</li>
        <li><strong>Testing:</strong> Unit tests, UI tests, instrumentation tests</li>
      </ul>
      <p>🤖 <strong>Apps Created:</strong> News reader, Chat app, Fitness tracker, Music player</p>', 
     'Develop Android apps using Kotlin and modern Android architecture', 
     'android-development-kotlin', 
     'https://images.unsplash.com/photo-1607252650355-f7fd0460ccdb?w=800&h=450&fit=crop', 
     @AdminId, @MobileCategoryId, 45, 'Intermediate', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 0),

    ('a5865303-c350-4b63-b3be-dbd95cfc12a0', 'Social Media Marketing Mastery', 
     '<h2>Dominate Social Media Platforms</h2>
      <p>Learn to create viral content and grow engaged audiences across all platforms:</p>
      <ul>
        <li><strong>Platform Strategies:</strong> Instagram, TikTok, YouTube, LinkedIn</li>
        <li><strong>Content Creation:</strong> Video editing, graphic design, copywriting</li>
        <li><strong>Community Building:</strong> Engagement strategies, influencer partnerships</li>
        <li><strong>Analytics:</strong> Performance tracking, ROI measurement</li>
        <li><strong>Monetization:</strong> Sponsorships, affiliate marketing, product sales</li>
      </ul>
      <p>📱 <strong>Results:</strong> Grow from 0 to 100K followers, Generate $10K+ monthly revenue</p>', 
     'Master social media marketing across all major platforms', 
     'social-media-marketing-mastery', 
     'https://images.unsplash.com/photo-1611926653458-09294b3142bf?w=800&h=450&fit=crop', 
     @AdminId, @MarketingCategoryId, 28, 'Beginner', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 0),

    ('3ec556d7-b7af-4976-a562-aaf9257911f5', 'Vue.js Complete Guide', 
     '<h2>Master Vue.js Framework</h2>
      <p>Build modern web applications with Vue.js, the progressive JavaScript framework:</p>
      <ul>
        <li><strong>Vue Fundamentals:</strong> Components, directives, computed properties</li>
        <li><strong>Advanced Features:</strong> Composition API, Vuex, Vue Router</li>
        <li><strong>Build Tools:</strong> Vite, Vue CLI, webpack configuration</li>
        <li><strong>Testing:</strong> Jest, Vue Test Utils, E2E testing</li>
        <li><strong>Performance:</strong> Code splitting, lazy loading, optimization</li>
      </ul>
      <p>⚡ <strong>Projects:</strong> Task manager, Blog platform, E-commerce site, Real-time chat</p>', 
     'Build modern web applications with Vue.js and its ecosystem', 
     'vuejs-complete-guide', 
     'https://images.unsplash.com/photo-1593720213428-28a5b9e94613?w=800&h=450&fit=crop', 
     @AdminId, @WebDevCategoryId, 38, 'Intermediate', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 0),

    ('82a87383-1d43-4d22-a410-6e88b369f82a', 'Big Data Analytics with Apache Spark', 
     '<h2>Process Large-Scale Data</h2>
      <p>Learn to work with massive datasets using Apache Spark and big data technologies:</p>
      <ul>
        <li><strong>Spark Fundamentals:</strong> RDDs, DataFrames, Spark SQL</li>
        <li><strong>Data Processing:</strong> ETL pipelines, data cleaning, transformations</li>
        <li><strong>Machine Learning:</strong> MLlib, distributed ML algorithms</li>
        <li><strong>Streaming:</strong> Real-time data processing, Kafka integration</li>
        <li><strong>Cloud Deployment:</strong> AWS EMR, Azure HDInsight, Google Dataproc</li>
      </ul>
      <p>🔥 <strong>Big Data Projects:</strong> Real-time analytics, Recommendation engine, Fraud detection</p>', 
     'Master big data processing with Apache Spark and distributed computing', 
     'big-data-analytics-spark', 
     'https://images.unsplash.com/photo-1518186285589-2f7649de83e0?w=800&h=450&fit=crop', 
     @AdminId, @DataScienceCategoryId, 50, 'Advanced', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 0),

    ('1a409d37-f322-4ded-8c45-d5c935aed1c9', 'E-commerce SEO Optimization', 
     '<h2>Dominate E-commerce Search Rankings</h2>
      <p>Specialized SEO strategies for e-commerce websites and online stores:</p>
      <ul>
        <li><strong>Technical SEO:</strong> Site speed, mobile optimization, schema markup</li>
        <li><strong>Product SEO:</strong> Product descriptions, image optimization, reviews</li>
        <li><strong>Category Pages:</strong> Faceted navigation, internal linking</li>
        <li><strong>Content Marketing:</strong> Blog content, buying guides, comparisons</li>
        <li><strong>Analytics:</strong> Conversion tracking, revenue attribution</li>
      </ul>
      <p>🛒 <strong>Case Studies:</strong> 300% organic traffic increase, $50K+ monthly revenue from SEO</p>', 
     'Optimize e-commerce websites for search engines and increase sales', 
     'ecommerce-seo-optimization', 
     'https://images.unsplash.com/photo-1556742049-0cfed4f6a45d?w=800&h=450&fit=crop', 
     @AdminId, @MarketingCategoryId, 20, 'Intermediate', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 0),

    ('209f94d0-fdec-44f7-868b-0075854aab5f', 'Angular Enterprise Development', 
     '<h2>Build Large-Scale Angular Applications</h2>
      <p>Master Angular for enterprise-level application development:</p>
      <ul>
        <li><strong>Angular Fundamentals:</strong> Components, services, dependency injection</li>
        <li><strong>Advanced Patterns:</strong> State management, lazy loading, micro-frontends</li>
        <li><strong>Testing Strategy:</strong> Unit tests, integration tests, E2E testing</li>
        <li><strong>Performance:</strong> Change detection, OnPush strategy, tree shaking</li>
        <li><strong>Enterprise Features:</strong> Authentication, authorization, monitoring</li>
      </ul>
      <p>🏢 <strong>Enterprise Projects:</strong> CRM system, HR portal, Financial dashboard</p>', 
     'Develop enterprise-grade applications with Angular and TypeScript', 
     'angular-enterprise-development', 
     'https://images.unsplash.com/photo-1555949963-aa79dcee981c?w=800&h=450&fit=crop', 
     @AdminId, @WebDevCategoryId, 65, 'Advanced', @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL, 0);

-- Get some course IDs for creating sections and other related data
DECLARE @ReactCourseId UNIQUEIDENTIFIER = (
    SELECT TOP 1 Id FROM Courses 
    WHERE Title = 'Complete React Developer Course' 
    ORDER BY CreatedDate DESC
);

DECLARE @PythonCourseId UNIQUEIDENTIFIER = (
    SELECT TOP 1 Id FROM Courses 
    WHERE Title = 'Python for Data Science Masterclass' 
    ORDER BY CreatedDate DESC
);

DECLARE @FlutterCourseId UNIQUEIDENTIFIER = (
    SELECT TOP 1 Id FROM Courses 
    WHERE Title = 'Flutter Mobile App Development' 
    ORDER BY CreatedDate DESC
);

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

-- Get section IDs for lessons and quizzes
DECLARE @ReactBasicsSection UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Sections WHERE Name = 'React Fundamentals');
DECLARE @PythonBasicsSection UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Sections WHERE Name = 'Python Basics');
DECLARE @FlutterBasicsSection UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Sections WHERE Name = 'Flutter Basics');
DECLARE @FlutterBuildingSection UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Sections WHERE Name = 'Building UI Components');

-- Insert Lessons
INSERT INTO [dbo].[Lessons] ([Id], [SectionId], [Title], [Description], [Slug], [VideoUrl], [Content], [PreviousId], [NextId], [DurationInMinutes], [CreatedDate], [CreatedBy], [LastModified], [LastModifiedBy], [IsDeleted], [DeletedAt])
VALUES 
    ('e6303af3-cde9-48ee-9b80-650eb335e742', @ReactBasicsSection, 'Introduction to React', 'Learn the basics of React library and its core concepts', 'introduction-to-react', 'https://www.youtube.com/embed/SqcY0GlETPk?si=-u75OH8m4Cs36BHC', '<h2>What is React?</h2><p>React is a JavaScript library for building user interfaces...</p>', NULL, '0e8d2fd9-e4c3-45f4-8504-c260af44e521', 25, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('0e8d2fd9-e4c3-45f4-8504-c260af44e521', @ReactBasicsSection, 'JSX and Components', 'Understanding JSX syntax and creating your first components', 'jsx-and-components', 'https://www.youtube.com/embed/dQw4w9WgXcQ?si=Xd0jJuDh6zGMnJB2', '<h2>JSX Syntax</h2><p>JSX allows you to write HTML-like syntax in JavaScript...</p>', 'e6303af3-cde9-48ee-9b80-650eb335e742', NULL, 30, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    
	('2c9e9ab3-35af-4c1f-82d8-2420dbb12ada', @PythonBasicsSection, 'Python Variables and Data Types', 'Learn about Python variables, strings, numbers, and lists', 'python-variables-data-types', 'https://www.youtube.com/embed/dQw4w9WgXcQ?si=Xd0jJuDh6zGMnJB2', '<h2>Python Data Types</h2><p>Python has several built-in data types...</p>', NULL, 'ed9c02e9-9c05-4a16-b252-fe8751f8d830', 20, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('ed9c02e9-9c05-4a16-b252-fe8751f8d830', @PythonBasicsSection, 'Control Structures in Python', 'Master if statements, loops, and functions', 'python-control-structures', 'https://www.youtube.com/embed/dQw4w9WgXcQ?si=Xd0jJuDh6zGMnJB2', '<h2>Control Flow</h2><p>Learn how to control program flow with conditionals and loops...</p>', '2c9e9ab3-35af-4c1f-82d8-2420dbb12ada', NULL, 35, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    
	('0e52342a-38db-4574-925f-fa14d3db727c', @FlutterBasicsSection, 'Flutter Installation and Setup', 'Set up your development environment for Flutter', 'flutter-installation-setup', 'https://www.youtube.com/embed/dQw4w9WgXcQ?si=Xd0jJuDh6zGMnJB2', '<h2>Getting Started</h2><p>Install Flutter SDK and set up your IDE...</p>', NULL, '8dc43831-457f-449f-a65f-9f73176c095e', 15, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL),
    ('8dc43831-457f-449f-a65f-9f73176c095e', @FlutterBasicsSection, 'Your First Flutter App', 'Create and run your first Flutter application', 'first-flutter-app', 'https://www.youtube.com/embed/dQw4w9WgXcQ?si=Xd0jJuDh6zGMnJB2', '<h2>Hello World App</h2><p>Build your first Flutter app step by step...</p>', '0e52342a-38db-4574-925f-fa14d3db727c', NULL, 40, @StaticDate, @AdminId, @StaticDate, @AdminId, 0, NULL);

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
    ('30a7c974-564c-4ad1-b315-ff3e0b2cbf75', @ReactIntroLesson, 'React Basics Cheat Sheet', 'Quick reference guide for React fundamentals', 'https://example.com/materials/react-cheat-sheet.pdf', 'PDF', @StaticDate, @AdminId, @StaticDate, @AdminId),
    ('1182a923-f164-4a99-8ab9-9f78cd184fd6', @ReactIntroLesson, 'Sample React Code', 'Example code files for the React introduction lesson', 'https://example.com/materials/react-intro-code.zip', 'ZIP', @StaticDate, @AdminId, @StaticDate, @AdminId),
    ('1a79a631-9b90-4605-a3f3-e492fdd2b610', @ReactIntroLesson, 'React Official Documentation', 'Link to official React documentation', 'https://reactjs.org/docs', 'URL', @StaticDate, @AdminId, @StaticDate, @AdminId),

    ('292257d9-8406-4498-83ea-3518c0f0896a', @PythonVariablesLesson, 'Python Data Types Reference', 'Comprehensive guide to Python data types', 'https://example.com/materials/python-data-types.pdf', 'PDF', @StaticDate, @AdminId, @StaticDate, @AdminId),
    ('385a060b-ab97-4e21-bc2d-d73ae7b70097', @PythonVariablesLesson, 'Practice Exercises', 'Hands-on exercises for Python variables', 'https://example.com/materials/python-exercises.py', 'PY', @StaticDate, @AdminId, @StaticDate, @AdminId),
    ('e1aea1c7-504e-48f0-a0bf-7043891414e9', @PythonVariablesLesson, 'Python Interactive Notebook', 'Jupyter notebook with examples', 'https://example.com/materials/python-variables.ipynb', 'IPYNB', @StaticDate, @AdminId, @StaticDate, @AdminId),

    ('c6db7e4c-c10f-4709-af3e-abca41a95a60', @FlutterSetupLesson, 'Flutter Installation Guide', 'Step-by-step installation instructions', 'https://example.com/materials/flutter-setup-guide.pdf', 'PDF', @StaticDate, @AdminId, @StaticDate, @AdminId),
    ('a0f9c8ad-dc48-4e28-a6d3-5cfb286c5aa3', @FlutterSetupLesson, 'IDE Configuration Files', 'Configuration files for VS Code and Android Studio', 'https://example.com/materials/flutter-ide-config.zip', 'ZIP', @StaticDate, @AdminId, @StaticDate, @AdminId),
    ('d1f49fff-fcaf-486e-8628-7e8ab733f2c6', @FlutterSetupLesson, 'Flutter Doctor Troubleshooting', 'Common issues and solutions for Flutter setup', 'https://example.com/materials/flutter-troubleshooting.md', 'MD', @StaticDate, @AdminId, @StaticDate, @AdminId),
    ('a5824513-7b2a-4cd4-b2f4-299df2abb446', @FlutterSetupLesson, 'Development Environment Checklist', 'Checklist to verify proper Flutter installation', 'https://example.com/materials/flutter-checklist.pdf', 'PDF', @StaticDate, @AdminId, @StaticDate, @AdminId);

-- Get some tag IDs for course-tag relationships
DECLARE @JavaScriptTag UNIQUEIDENTIFIER = (SELECT Id FROM Tags WHERE Name = 'JavaScript');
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

-- Add more course-tag relationships for other courses
DECLARE @FullStackCourseId UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Courses WHERE Title = 'Full Stack JavaScript Development');
DECLARE @CSSCourseId UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Courses WHERE Title = 'Advanced CSS and Responsive Design');
DECLARE @SEOCourseId UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Courses WHERE Title = 'E-commerce SEO Optimization');

INSERT INTO [dbo].[CourseTags] ([CoursesId], [TagsId])
VALUES 
    -- Full Stack Course tags
    (@FullStackCourseId, @JavaScriptTag),
    (@FullStackCourseId, @ReactTag),
    (@FullStackCourseId, @APITag),
    
    -- CSS Course tags
    (@CSSCourseId, @CSSTag),
    (@CSSCourseId, @JavaScriptTag),
    
    -- SEO Course tags
    (@SEOCourseId, @SEOTag);

PRINT 'Data insertion completed successfully!';
PRINT 'Inserted:';
PRINT '- 4 Categories';
PRINT '- 8 Tags'; 
PRINT '- 3 Contacts';
PRINT '- 15 Courses with detailed descriptions';
PRINT '- Multiple Sections';
PRINT '- Sample Lessons';
PRINT '- 3 Quizzes with Questions and Answers';
PRINT '- 3 UserQuiz attempts (1 perfect score, 1 partial score, 1 zero)';
PRINT '- Lesson Materials';
PRINT '- Course-Tag relationships';