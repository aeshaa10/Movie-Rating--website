using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MovieRatingWebsite.Migrations
{
    /// <inheritdoc />
    public partial class UpdateMoviePosters : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    JoinDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Movies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Genre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Director = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReleaseYear = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AverageRating = table.Column<double>(type: "float", nullable: false),
                    TotalReviews = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Movies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MovieId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    ReviewDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reviews_Movies_MovieId",
                        column: x => x.MovieId,
                        principalTable: "Movies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Movies",
                columns: new[] { "Id", "AverageRating", "CreatedDate", "Description", "Director", "Genre", "ImageUrl", "ReleaseYear", "Title", "TotalReviews" },
                values: new object[,]
                {
                    { 1, 4.7999999999999998, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Two imprisoned men bond over a number of years, finding solace and eventual redemption through acts of common decency.", "Frank Darabont", "Drama", "https://m.media-amazon.com/images/M/MV5BNDE3ODcxYzMtY2YzZC00NmNlLWJiNDMtZDViZWM2MzIxZDYwXkEyXkFqcGdeQXVyNjAwNDUxODI@._V1_FMjpg_UX1000_.jpg", 1994, "The Shawshank Redemption", 0 },
                    { 2, 4.7000000000000002, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "The aging patriarch of an organized crime dynasty transfers control of his clandestine empire to his reluctant son.", "Francis Ford Coppola", "Crime", "https://m.media-amazon.com/images/M/MV5BM2MyNjYxNmUtYTAwNi00MTYxLWJmNWYtYzZlODY3ZTk3OTFlXkEyXkFqcGdeQXVyNzkwMjQ5NzM@._V1_FMjpg_UX1000_.jpg", 1972, "The Godfather", 0 },
                    { 3, 4.5999999999999996, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "When the menace known as the Joker wreaks havoc and chaos on the people of Gotham, Batman must accept one of the greatest psychological and physical tests.", "Christopher Nolan", "Action", "https://m.media-amazon.com/images/M/MV5BMTMxNTMwODM0NF5BMl5BanBnXkFtZTcwODAyMTk2Mw@@._V1_FMjpg_UX1000_.jpg", 2008, "The Dark Knight", 0 },
                    { 4, 4.5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "The lives of two mob hitmen, a boxer, a gangster and his wife intertwine in four tales of violence and redemption.", "Quentin Tarantino", "Crime", "https://m.media-amazon.com/images/M/MV5BNGNhMDIzZTUtNTBlZi00MTRlLWFjM2ItYzViMjE3YzI5MjljXkEyXkFqcGdeQXVyNzkwMjQ5NzM@._V1_FMjpg_UX1000_.jpg", 1994, "Pulp Fiction", 0 },
                    { 5, 4.4000000000000004, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A thief who steals corporate secrets through the use of dream-sharing technology is given the inverse task of planting an idea.", "Christopher Nolan", "Sci-Fi", "https://m.media-amazon.com/images/M/MV5BMjAxMzY3NjcxNF5BMl5BanBnXkFtZTcwNTI5OTM0Mw@@._V1_FMjpg_UX1000_.jpg", 2010, "Inception", 0 },
                    { 6, 4.2999999999999998, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "The presidencies of Kennedy and Johnson, the Vietnam War, and other historical events unfold from the perspective of an Alabama man.", "Robert Zemeckis", "Drama", "https://m.media-amazon.com/images/M/MV5BNWIwODRlZTUtY2U3ZS00Yzg1LWJhNzYtMmZiYmEyNmU1NjMzXkEyXkFqcGdeQXVyMTQxNzMzNDI@._V1_FMjpg_UX1000_.jpg", 1994, "Forrest Gump", 0 },
                    { 7, 4.7000000000000002, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A computer hacker learns about the true nature of reality and his role in the war against its controllers.", "Lana Wachowski", "Sci-Fi", "https://m.media-amazon.com/images/M/MV5BNzQzOTk3OTAtNDQ0Zi00ZTVkLWI0MTEtMDllZjNkYzNjNTc4L2ltYWdlXkEyXkFqcGdeQXVyNjU0OTQ0OTY@._V1_FMjpg_UX1000_.jpg", 1999, "The Matrix", 0 },
                    { 8, 4.5999999999999996, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "The story of Henry Hill and his life in the mob, covering his relationship with his wife and his partners.", "Martin Scorsese", "Crime", "https://via.placeholder.com/400x600/1a1a2e/eee?text=Goodfellas", 1990, "Goodfellas", 0 },
                    { 9, 4.5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A team of explorers travel through a wormhole in space in an attempt to ensure humanity's survival.", "Christopher Nolan", "Sci-Fi", "https://m.media-amazon.com/images/M/MV5BZjdkOTU3MDktN2IxOS00OGEyLWFmMjktY2FiMmZkNWIyODZiXkEyXkFqcGdeQXVyMTMxODk2OTU@._V1_FMjpg_UX1000_.jpg", 2014, "Interstellar", 0 },
                    { 10, 4.7999999999999998, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Gandalf and Aragorn lead the World of Men against Sauron's army to draw his gaze from Frodo and Sam.", "Peter Jackson", "Fantasy", "https://m.media-amazon.com/images/M/MV5BNzA5ZDNlZWMtM2NhNS00NDJjLTk4NDItYTRmY2EwMWZlMTY3XkEyXkFqcGdeQXVyNzkwMjQ5NzM@._V1_FMjpg_UX1000_.jpg", 2003, "The Lord of the Rings: The Return of the King", 0 },
                    { 11, 4.5999999999999996, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "An insomniac office worker and a devil-may-care soap maker form an underground fight club.", "David Fincher", "Drama", "https://via.placeholder.com/400x600/1a1a2e/eee?text=Fight+Club", 1999, "Fight Club", 0 },
                    { 12, 4.7000000000000002, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "After the Rebels are brutally overpowered by the Empire, Luke Skywalker begins Jedi training with Yoda.", "Irvin Kershner", "Sci-Fi", "https://via.placeholder.com/400x600/1a1a2e/eee?text=Star+Wars", 1980, "Star Wars: Episode V", 0 },
                    { 13, 4.5999999999999996, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A young FBI cadet must receive the help of an incarcerated cannibal killer to catch another serial killer.", "Jonathan Demme", "Thriller", "https://via.placeholder.com/400x600/1a1a2e/eee?text=Silence+of+the+Lambs", 1991, "The Silence of the Lambs", 0 },
                    { 14, 4.7000000000000002, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Following the Normandy Landings, a group of soldiers go behind enemy lines to retrieve a paratrooper.", "Steven Spielberg", "War", "https://via.placeholder.com/400x600/1a1a2e/eee?text=Saving+Private+Ryan", 1998, "Saving Private Ryan", 0 },
                    { 15, 4.5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A poor family schemes to become employed by a wealthy family by infiltrating their household.", "Bong Joon Ho", "Thriller", "https://via.placeholder.com/400x600/1a1a2e/eee?text=Parasite", 2019, "Parasite", 0 },
                    { 16, 4.5999999999999996, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "The lives of guards on Death Row are affected by one of their charges: a black man accused of child murder.", "Frank Darabont", "Drama", "https://via.placeholder.com/400x600/1a1a2e/eee?text=The+Green+Mile", 1999, "The Green Mile", 0 },
                    { 17, 4.5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A former Roman General sets out to exact vengeance against the corrupt emperor who murdered his family.", "Ridley Scott", "Action", "https://via.placeholder.com/400x600/1a1a2e/eee?text=Gladiator", 2000, "Gladiator", 0 },
                    { 18, 4.7999999999999998, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "In German-occupied Poland, industrialist Oskar Schindler saves his Jewish employees from the Holocaust.", "Steven Spielberg", "Drama", "https://via.placeholder.com/400x600/1a1a2e/eee?text=Schindler's+List", 1993, "Schindler's List", 0 },
                    { 19, 4.4000000000000004, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "An undercover cop and a mole in the police attempt to identify each other while infiltrating an Irish gang.", "Martin Scorsese", "Crime", "https://via.placeholder.com/400x600/1a1a2e/eee?text=The+Departed", 2006, "The Departed", 0 },
                    { 20, 4.5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A promising young drummer enrolls at a cut-throat music conservatory where his dreams hang in the balance.", "Damien Chazelle", "Drama", "https://via.placeholder.com/400x600/1a1a2e/eee?text=Whiplash", 2014, "Whiplash", 0 },
                    { 21, 4.4000000000000004, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "After a tragic accident, two stage magicians engage in a battle to create the ultimate illusion.", "Christopher Nolan", "Mystery", "https://images.unsplash.com/photo-1489599849927-2ee91cede3ba?w=400", 2006, "The Prestige", 0 },
                    { 22, 4.5999999999999996, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Lion prince Simba flees his kingdom after his father's murder, only to learn the true meaning of responsibility.", "Roger Allers", "Animation", "https://images.unsplash.com/photo-1574267432644-f610f8b4f681?w=400", 1994, "The Lion King", 0 },
                    { 23, 4.5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A sole survivor tells of the twisty events leading up to a horrific gun battle on a boat.", "Bryan Singer", "Crime", "https://images.unsplash.com/photo-1536440136628-849c177e76a1?w=400", 1995, "The Usual Suspects", 0 },
                    { 24, 4.5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A Polish Jewish musician struggles to survive the destruction of the Warsaw ghetto of World War II.", "Roman Polanski", "Drama", "https://images.unsplash.com/photo-1511379938547-c1f69419868d?w=400", 2002, "The Pianist", 0 },
                    { 25, 4.4000000000000004, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "After the devastating events of Infinity War, the Avengers assemble once more to reverse Thanos' actions.", "Anthony Russo", "Action", "https://images.unsplash.com/photo-1509347528160-9a9e33742cdb?w=400", 2019, "Avengers: Endgame", 0 },
                    { 26, 4.5999999999999996, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Two boys growing up in a violent neighborhood of Rio de Janeiro take different paths in life.", "Fernando Meirelles", "Crime", "https://images.unsplash.com/photo-1574267432644-f610f8b4f681?w=400", 2002, "City of God", 0 },
                    { 27, 4.7000000000000002, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "During her family's move to the suburbs, a sullen girl wanders into a world ruled by gods and witches.", "Hayao Miyazaki", "Animation", "https://images.unsplash.com/photo-1578632292335-df3abbb0d586?w=400", 2001, "Spirited Away", 0 },
                    { 28, 4.5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marty McFly is accidentally sent 30 years into the past in a time-traveling DeLorean.", "Robert Zemeckis", "Sci-Fi", "https://images.unsplash.com/photo-1518676590629-3dcbd9c5a5c9?w=400", 1985, "Back to the Future", 0 },
                    { 29, 4.5999999999999996, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A cynical American expatriate must choose between love and nobility in World War II Morocco.", "Michael Curtiz", "Romance", "https://images.unsplash.com/photo-1485846234645-a62644f84728?w=400", 1942, "Casablanca", 0 },
                    { 30, 4.5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "After he becomes a quadriplegic, a wealthy man hires a young man to be his caregiver.", "Olivier Nakache", "Comedy", "https://images.unsplash.com/photo-1489599849927-2ee91cede3ba?w=400", 2011, "The Intouchables", 0 },
                    { 31, 4.4000000000000004, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ellen Ripley is sent back to the planet where her crew encountered the hostile Alien creature.", "James Cameron", "Sci-Fi", "https://images.unsplash.com/photo-1446776653964-20c1d3a81b06?w=400", 1986, "Aliens", 0 },
                    { 32, 4.5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A mysterious stranger joins forces with a notorious desperado to protect a beautiful widow.", "Sergio Leone", "Western", "https://images.unsplash.com/photo-1574267432644-f610f8b4f681?w=400", 1968, "Once Upon a Time in the West", 0 },
                    { 33, 4.4000000000000004, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A family heads to an isolated hotel for the winter where a sinister presence influences the father.", "Stanley Kubrick", "Horror", "https://images.unsplash.com/photo-1560169897-fc0cdbdfa4d5?w=400", 1980, "The Shining", 0 },
                    { 34, 4.5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A freed slave sets out to rescue his wife from a brutal Mississippi plantation owner.", "Quentin Tarantino", "Western", "https://images.unsplash.com/photo-1594908900066-3f47337549d8?w=400", 2012, "Django Unchained", 0 },
                    { 35, 4.5999999999999996, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "In the distant future, a small waste-collecting robot embarks on a space journey.", "Andrew Stanton", "Animation", "https://images.unsplash.com/photo-1578632292335-df3abbb0d586?w=400", 2008, "WALL-E", 0 },
                    { 36, 4.5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A former neo-nazi skinhead tries to prevent his younger brother from going down the same path.", "Tony Kaye", "Drama", "https://images.unsplash.com/photo-1485846234645-a62644f84728?w=400", 1998, "American History X", 0 },
                    { 37, 4.2999999999999998, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A writer encounters the owner of an aging hotel who tells of his early years serving as a lobby boy.", "Wes Anderson", "Comedy", "https://images.unsplash.com/photo-1489599849927-2ee91cede3ba?w=400", 2014, "The Grand Budapest Hotel", 0 },
                    { 38, 4.4000000000000004, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "After refusing a suicidal attack, a general accuses his soldiers of cowardice.", "Stanley Kubrick", "War", "https://images.unsplash.com/photo-1574267432644-f610f8b4f681?w=400", 1957, "Paths of Glory", 0 },
                    { 39, 4.2999999999999998, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Eight years after the Joker's reign, Batman is forced from exile to save Gotham from Bane.", "Christopher Nolan", "Action", "https://images.unsplash.com/photo-1509347528160-9a9e33742cdb?w=400", 2012, "The Dark Knight Rises", 0 },
                    { 40, 4.2999999999999998, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "After a simple jewelry heist goes wrong, the surviving criminals begin to suspect a police informant.", "Quentin Tarantino", "Crime", "https://images.unsplash.com/photo-1536440136628-849c177e76a1?w=400", 1992, "Reservoir Dogs", 0 },
                    { 41, 4.4000000000000004, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "In Gotham City, mentally troubled comedian Arthur Fleck is disregarded by society.", "Todd Phillips", "Drama", "https://images.unsplash.com/photo-1485846234645-a62644f84728?w=400", 2019, "Joker", 0 },
                    { 42, 4.4000000000000004, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Scottish warrior William Wallace leads his countrymen in rebellion against English tyranny.", "Mel Gibson", "War", "https://images.unsplash.com/photo-1594908900066-3f47337549d8?w=400", 1995, "Braveheart", 0 },
                    { 43, 4.5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A U.S. Army captain is sent on a dangerous mission into Cambodia to assassinate a renegade colonel.", "Francis Ford Coppola", "War", "https://images.unsplash.com/photo-1574267432644-f610f8b4f681?w=400", 1979, "Apocalypse Now", 0 },
                    { 44, 4.5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A cowboy doll is threatened when a new spaceman action figure supplants him as top toy.", "John Lasseter", "Animation", "https://images.unsplash.com/photo-1578632292335-df3abbb0d586?w=400", 1995, "Toy Story", 0 },
                    { 45, 4.2999999999999998, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "After being kidnapped and imprisoned for 15 years, a man is released and seeks revenge.", "Park Chan-wook", "Thriller", "https://images.unsplash.com/photo-1560169897-fc0cdbdfa4d5?w=400", 2003, "Oldboy", 0 },
                    { 46, 4.4000000000000004, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Amélie is an innocent waitress who decides to help those around her and discovers love.", "Jean-Pierre Jeunet", "Romance", "https://images.unsplash.com/photo-1489599849927-2ee91cede3ba?w=400", 2001, "Amélie", 0 },
                    { 47, 4.4000000000000004, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A Jewish barber loses his memory and is mistaken for the dictator of his country.", "Charlie Chaplin", "Comedy", "https://images.unsplash.com/photo-1489599849927-2ee91cede3ba?w=400", 1940, "The Great Dictator", 0 },
                    { 48, 4.2999999999999998, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Four individuals spiral into addiction as their dreams crumble around them.", "Darren Aronofsky", "Drama", "https://images.unsplash.com/photo-1485846234645-a62644f84728?w=400", 2000, "Requiem for a Dream", 0 },
                    { 49, 4.4000000000000004, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Allied soldiers and a theater owner execute a plot to kill Nazi leaders.", "Quentin Tarantino", "War", "https://images.unsplash.com/photo-1574267432644-f610f8b4f681?w=400", 2009, "Inglourious Basterds", 0 },
                    { 50, 4.2999999999999998, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A couple undergoes a procedure to erase each other from their memories.", "Michel Gondry", "Romance", "https://images.unsplash.com/photo-1489599849927-2ee91cede3ba?w=400", 2004, "Eternal Sunshine of the Spotless Mind", 0 },
                    { 51, 4.5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Following the death of publishing tycoon Charles Kane, reporters scramble to uncover his life story.", "Orson Welles", "Drama", "https://images.unsplash.com/photo-1485846234645-a62644f84728?w=400", 1941, "Citizen Kane", 0 },
                    { 52, 4.4000000000000004, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A pragmatic U.S. Marine observes the dehumanizing effects of the Vietnam War.", "Stanley Kubrick", "War", "https://images.unsplash.com/photo-1574267432644-f610f8b4f681?w=400", 1987, "Full Metal Jacket", 0 },
                    { 53, 4.2999999999999998, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A boy who communicates with spirits seeks the help of a child psychologist.", "M. Night Shyamalan", "Thriller", "https://images.unsplash.com/photo-1560169897-fc0cdbdfa4d5?w=400", 1999, "The Sixth Sense", 0 },
                    { 54, 4.5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Teen Miles Morales becomes Spider-Man and must help fend off a threat to all realities.", "Bob Persichetti", "Animation", "https://images.unsplash.com/photo-1578632292335-df3abbb0d586?w=400", 2018, "Spider-Man: Into the Spider-Verse", 0 },
                    { 55, 4.4000000000000004, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Two British soldiers receive seemingly impossible orders during World War I.", "Sam Mendes", "War", "https://images.unsplash.com/photo-1574267432644-f610f8b4f681?w=400", 2019, "1917", 0 },
                    { 56, 4.2999999999999998, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "An insurance salesman discovers his life is actually a reality TV show.", "Peter Weir", "Drama", "https://images.unsplash.com/photo-1485846234645-a62644f84728?w=400", 1998, "The Truman Show", 0 },
                    { 57, 4.4000000000000004, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A story of family, greed, and competition set during the Southern California oil boom.", "Paul Thomas Anderson", "Drama", "https://images.unsplash.com/photo-1485846234645-a62644f84728?w=400", 2007, "There Will Be Blood", 0 },
                    { 58, 4.5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "An elderly man fulfills his dream to see South America by tying thousands of balloons to his house.", "Pete Docter", "Animation", "https://images.unsplash.com/photo-1578632292335-df3abbb0d586?w=400", 2009, "Up", 0 },
                    { 59, 4.2999999999999998, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Based on the true story of Jordan Belfort's rise and fall as a stockbroker.", "Martin Scorsese", "Crime", "https://images.unsplash.com/photo-1536440136628-849c177e76a1?w=400", 2013, "The Wolf of Wall Street", 0 },
                    { 60, 4.2999999999999998, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A group of professional thieves pull off a score, pursued by an LAPD detective.", "Michael Mann", "Action", "https://images.unsplash.com/photo-1509347528160-9a9e33742cdb?w=400", 1995, "Heat", 0 },
                    { 61, 4.4000000000000004, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "An aging warlord retires, handing over his empire to his three sons.", "Akira Kurosawa", "Drama", "https://images.unsplash.com/photo-1485846234645-a62644f84728?w=400", 1985, "Ran", 0 },
                    { 62, 4.4000000000000004, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A woman rebels against a tyrannical ruler in post-apocalyptic Australia.", "George Miller", "Action", "https://images.unsplash.com/photo-1594908900066-3f47337549d8?w=400", 2015, "Mad Max: Fury Road", 0 },
                    { 63, 4.5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "The story of American founding father Alexander Hamilton through revolutionary hip-hop.", "Thomas Kail", "Musical", "https://images.unsplash.com/photo-1511379938547-c1f69419868d?w=400", 2020, "Hamilton", 0 },
                    { 64, 4.4000000000000004, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A lawyer defends a black man accused of rape in the Depression-era South.", "Robert Mulligan", "Drama", "https://images.unsplash.com/photo-1485846234645-a62644f84728?w=400", 1962, "To Kill a Mockingbird", 0 },
                    { 65, 4.4000000000000004, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A family of undercover superheroes tries to live a quiet suburban life.", "Brad Bird", "Animation", "https://images.unsplash.com/photo-1578632292335-df3abbb0d586?w=400", 2004, "The Incredibles", 0 },
                    { 66, 4.2999999999999998, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Allied soldiers are surrounded by the German Army and evacuated during WWII.", "Christopher Nolan", "War", "https://images.unsplash.com/photo-1574267432644-f610f8b4f681?w=400", 2017, "Dunkirk", 0 },
                    { 67, 4.4000000000000004, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A janitor at M.I.T. is discovered to be a mathematical genius.", "Gus Van Sant", "Drama", "https://images.unsplash.com/photo-1485846234645-a62644f84728?w=400", 1997, "Good Will Hunting", 0 },
                    { 68, 4.2999999999999998, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A research team in Antarctica is hunted by a shape-shifting alien.", "John Carpenter", "Horror", "https://images.unsplash.com/photo-1560169897-fc0cdbdfa4d5?w=400", 1982, "The Thing", 0 },
                    { 69, 4.2999999999999998, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Violence and mayhem ensue after a hunter stumbles upon drug money.", "Joel Coen", "Crime", "https://images.unsplash.com/photo-1536440136628-849c177e76a1?w=400", 2007, "No Country for Old Men", 0 },
                    { 70, 4.5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A clownfish searches for his missing son with help from a regal blue tang.", "Andrew Stanton", "Animation", "https://images.unsplash.com/photo-1578632292335-df3abbb0d586?w=400", 2003, "Finding Nemo", 0 },
                    { 71, 4.2999999999999998, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "In a future British dystopia, a masked vigilante plots to overthrow the totalitarian government.", "James McTeigue", "Action", "https://images.unsplash.com/photo-1509347528160-9a9e33742cdb?w=400", 2005, "V for Vendetta", 0 },
                    { 72, 4.2999999999999998, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A tale of greed, deception, and corruption in Las Vegas during the 1970s and 80s.", "Martin Scorsese", "Crime", "https://images.unsplash.com/photo-1574267432644-f610f8b4f681?w=400", 1995, "Casino", 0 },
                    { 73, 4.2000000000000002, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "In the future, a sadistic gang leader undergoes experimental behavior modification.", "Stanley Kubrick", "Sci-Fi", "https://images.unsplash.com/photo-1518676590629-3dcbd9c5a5c9?w=400", 1971, "A Clockwork Orange", 0 },
                    { 74, 4.2999999999999998, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A man tries to rise in his company by letting executives use his apartment.", "Billy Wilder", "Comedy", "https://images.unsplash.com/photo-1489599849927-2ee91cede3ba?w=400", 1960, "The Apartment", 0 },
                    { 75, 4.4000000000000004, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A blade runner must pursue and terminate four replicants who have returned to Earth.", "Ridley Scott", "Sci-Fi", "https://images.unsplash.com/photo-1518676590629-3dcbd9c5a5c9?w=400", 1982, "Blade Runner", 0 },
                    { 76, 4.4000000000000004, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "An American writer arrives in Vienna to find his friend murdered.", "Carol Reed", "Thriller", "https://images.unsplash.com/photo-1560169897-fc0cdbdfa4d5?w=400", 1949, "The Third Man", 0 },
                    { 77, 4.4000000000000004, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A rat who dreams of becoming a chef forms an alliance with a restaurant's garbage boy.", "Brad Bird", "Animation", "https://images.unsplash.com/photo-1578632292335-df3abbb0d586?w=400", 2007, "Ratatouille", 0 },
                    { 78, 4.2999999999999998, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Three very different cops in 1950s Los Angeles uncover layers of conspiracy.", "Curtis Hanson", "Crime", "https://images.unsplash.com/photo-1536440136628-849c177e76a1?w=400", 1997, "L.A. Confidential", 0 },
                    { 79, 4.4000000000000004, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "An NYPD officer tries to save his wife and others taken hostage by German terrorists.", "John McTiernan", "Action", "https://images.unsplash.com/photo-1509347528160-9a9e33742cdb?w=400", 1988, "Die Hard", 0 },
                    { 80, 4.2999999999999998, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "In a futuristic city divided by class, a workers' son and industrialist's daughter unite.", "Fritz Lang", "Sci-Fi", "https://images.unsplash.com/photo-1518676590629-3dcbd9c5a5c9?w=400", 1927, "Metropolis", 0 },
                    { 81, 4.4000000000000004, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A young woman is cursed with an old body and seeks help from a wizard and his castle.", "Hayao Miyazaki", "Animation", "https://images.unsplash.com/photo-1578632292335-df3abbb0d586?w=400", 2004, "Howl's Moving Castle", 0 },
                    { 82, 4.2999999999999998, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Two grifters team up to take down a mob boss in 1930s Chicago.", "George Roy Hill", "Crime", "https://images.unsplash.com/photo-1574267432644-f610f8b4f681?w=400", 1973, "The Sting", 0 },
                    { 83, 4.2999999999999998, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "King Arthur and his knights embark on a quest for the Holy Grail.", "Terry Gilliam", "Comedy", "https://images.unsplash.com/photo-1489599849927-2ee91cede3ba?w=400", 1975, "Monty Python and the Holy Grail", 0 },
                    { 84, 4.4000000000000004, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A theme park suffers a major power breakdown allowing its cloned dinosaurs to run amok.", "Steven Spielberg", "Adventure", "https://images.unsplash.com/photo-1483791424735-e9ad0209eea2?w=400", 1993, "Jurassic Park", 0 },
                    { 85, 4.2000000000000002, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Unscrupulous boxing promoters, violent bookmakers and a Russian gangster vie for a diamond.", "Guy Ritchie", "Crime", "https://images.unsplash.com/photo-1536440136628-849c177e76a1?w=400", 2000, "Snatch", 0 },
                    { 86, 4.2999999999999998, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A Cuban immigrant becomes a powerful drug lord in Miami.", "Brian De Palma", "Crime", "https://images.unsplash.com/photo-1574267432644-f610f8b4f681?w=400", 1983, "Scarface", 0 },
                    { 87, 4.2000000000000002, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jeff Lebowski seeks restitution after being mistaken for a millionaire with the same name.", "Joel Coen", "Comedy", "https://images.unsplash.com/photo-1489599849927-2ee91cede3ba?w=400", 1998, "The Big Lebowski", 0 },
                    { 88, 4.2999999999999998, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A Southern belle struggles with the destruction of her world during the Civil War.", "Victor Fleming", "Romance", "https://images.unsplash.com/photo-1485846234645-a62644f84728?w=400", 1939, "Gone with the Wind", 0 },
                    { 89, 4.2999999999999998, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A cyborg assassin is sent back in time to kill Sarah Connor.", "James Cameron", "Sci-Fi", "https://images.unsplash.com/photo-1518676590629-3dcbd9c5a5c9?w=400", 1984, "The Terminator", 0 },
                    { 90, 4.4000000000000004, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "The toys are mistakenly delivered to a day-care center and must find their way home.", "Lee Unkrich", "Animation", "https://images.unsplash.com/photo-1578632292335-df3abbb0d586?w=400", 2010, "Toy Story 3", 0 },
                    { 91, 4.4000000000000004, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A prince seeks a cure while embroiled in a battle between a mining town and forest gods.", "Hayao Miyazaki", "Animation", "https://images.unsplash.com/photo-1578632292335-df3abbb0d586?w=400", 1997, "Princess Mononoke", 0 },
                    { 92, 4.2000000000000002, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A retired detective suffering from acrophobia investigates a woman's strange activities.", "Alfred Hitchcock", "Thriller", "https://images.unsplash.com/photo-1560169897-fc0cdbdfa4d5?w=400", 1958, "Vertigo", 0 },
                    { 93, 4.2999999999999998, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A retired legal counselor writes a novel hoping to find closure for a crime that haunts him.", "Juan José Campanella", "Thriller", "https://images.unsplash.com/photo-1560169897-fc0cdbdfa4d5?w=400", 2009, "The Secret in Their Eyes", 0 },
                    { 94, 4.4000000000000004, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A professional assassin reluctantly takes in a 12-year-old girl after her family is murdered.", "Luc Besson", "Action", "https://images.unsplash.com/photo-1509347528160-9a9e33742cdb?w=400", 1994, "Léon: The Professional", 0 },
                    { 95, 4.4000000000000004, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "The crew of a commercial spacecraft encounters a deadly alien creature.", "Ridley Scott", "Horror", "https://images.unsplash.com/photo-1560169897-fc0cdbdfa4d5?w=400", 1979, "Alien", 0 },
                    { 96, 4.7999999999999998, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Two imprisoned men bond over a number of years, finding solace and eventual redemption.", "Frank Darabont", "Drama", "https://images.unsplash.com/photo-1489599849927-2ee91cede3ba?w=400", 1994, "The Shawshank Redemption", 0 },
                    { 97, 4.2999999999999998, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A screenwriter develops a dangerous relationship with a faded film star.", "Billy Wilder", "Drama", "https://images.unsplash.com/photo-1485846234645-a62644f84728?w=400", 1950, "Sunset Boulevard", 0 },
                    { 98, 4.2999999999999998, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "An insane general triggers a path to nuclear holocaust that only the War Room can stop.", "Stanley Kubrick", "Comedy", "https://images.unsplash.com/photo-1489599849927-2ee91cede3ba?w=400", 1964, "Dr. Strangelove", 0 },
                    { 99, 4.2999999999999998, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A veteran British barrister defends a man accused of murdering a rich widow.", "Billy Wilder", "Mystery", "https://images.unsplash.com/photo-1560169897-fc0cdbdfa4d5?w=400", 1957, "Witness for the Prosecution", 0 },
                    { 100, 4.2000000000000002, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Two Americans searching for gold in Mexico join forces with an old prospector.", "John Huston", "Adventure", "https://images.unsplash.com/photo-1483791424735-e9ad0209eea2?w=400", 1948, "The Treasure of the Sierra Madre", 0 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_MovieId",
                table: "Reviews",
                column: "MovieId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Movies");
        }
    }
}
