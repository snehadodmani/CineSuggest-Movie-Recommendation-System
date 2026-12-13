using CineSuggest.Models;

namespace CineSuggest.Data;

/// <summary>All films in the library. TrailerId is the YouTube video id (null = use the YouTube search link).</summary>
public static class MovieCatalog
{
    public static readonly (string T, string G, string L, int Y, decimal R, string D, string V)[] Data =
    {
        ("Inception","Sci-Fi, Action, Thriller","English",2010,4.4m,"A thief who steals secrets from inside dreams is offered one last job: planting an idea in a target's mind.","YoHD9XEInc0"),
        ("Interstellar","Sci-Fi, Drama, Adventure","English",2014,4.3m,"With Earth failing, a former pilot leads a crew through a wormhole in search of a new home for humanity.","zSWdZVtXT7E"),
        ("The Dark Knight","Action, Crime, Thriller","English",2008,4.5m,"Batman faces the Joker, an anarchic criminal who pushes Gotham and its hero to the breaking point.","EXeTwQWrcwY"),
        ("The Matrix","Sci-Fi, Action","English",1999,4.3m,"A hacker learns his reality is a simulation and joins a rebellion against the machines that run it.","vKQi3bBA1y8"),
        ("Blade Runner 2049","Sci-Fi, Drama, Thriller","English",2017,4.1m,"A new replicant hunter uncovers a buried secret that could blur the line between humans and androids.","gCcx85zbxz4"),
        ("Dune","Sci-Fi, Adventure, Drama","English",2021,4.0m,"A young heir is pulled into a war over the desert planet that produces the universe's most precious resource.","n9xhJrPXop4"),
        ("The Shawshank Redemption","Drama, Crime","English",1994,4.6m,"A banker jailed for a crime he says he did not commit finds hope, friendship and a way out over decades inside.",null),
        ("Forrest Gump","Drama, Romance","English",1994,4.4m,"A kind-hearted man drifts through decades of American history while holding on to his childhood love.","bLvqoHBptjg"),
        ("Mad Max: Fury Road","Action, Adventure, Sci-Fi","English",2015,4.0m,"In a wasteland ruled by a tyrant, a drifter and a rebel commander race across the desert toward freedom.","hEJnMQG9ev8"),
        ("The Grand Budapest Hotel","Comedy, Drama, Adventure","English",2014,4.0m,"A legendary concierge and his lobby boy get tangled in a theft, a family fortune and a murder case.","1Fg5iWmQjwk"),
        ("Get Out","Horror, Thriller","English",2017,3.8m,"A young photographer meets his girlfriend's family and slowly realises their warmth hides something sinister.","DzfpyUB60YY"),
        ("Spider-Man: Into the Spider-Verse","Animation, Action, Adventure","English",2018,4.2m,"Teen Miles Morales becomes Spider-Man and meets heroes from other dimensions who share the mask.","g4Hbz2jLxvQ"),
        ("Coco","Animation, Family, Adventure","English",2017,4.2m,"A music-loving boy crosses into the Land of the Dead to uncover his family's secret.","Rvr68u6k5sI"),
        ("La La Land","Romance, Musical, Drama","English",2016,4.0m,"An aspiring actress and a jazz pianist fall in love in Los Angeles while chasing their dreams.","0pdqf4P9MB8"),
        ("3 Idiots","Comedy, Drama","Hindi",2009,4.2m,"Three engineering students' friendship is tested as one of them challenges rote learning and pressure to succeed.","xvszmNXdM4w"),
        ("Dangal","Drama, Sports","Hindi",2016,4.2m,"A former wrestler trains his daughters to become champions in the face of social expectations.","x_7YlGv9u1g"),
        ("Lagaan","Drama, Sports, Musical","Hindi",2001,4.1m,"Villagers crushed by taxes accept a cricket match against British officers as their only way to win relief.",null),
        ("Zindagi Na Milegi Dobara","Comedy, Drama, Adventure","Hindi",2011,4.1m,"Three friends on a bachelor trip across Spain confront their fears, secrets and each other.",null),
        ("Andhadhun","Thriller, Comedy, Crime","Hindi",2018,4.2m,"A pianist pretending to be blind witnesses a crime and is pulled into a web of lies.",null),
        ("Dilwale Dulhania Le Jayenge","Romance, Drama","Hindi",1995,4.0m,"Two young Indians fall in love on a trip across Europe but must win over a traditional father.",null),
        ("Tumbbad","Horror, Fantasy","Hindi",2018,4.1m,"A man's hunt for a cursed ancestral treasure leads him to a forgotten god and a terrible price.",null),
        ("Vikram","Action, Thriller","Tamil",2022,4.0m,"An undercover squad investigates a string of masked killings that lead to a vast drug network.",null),
        ("Soorarai Pottru","Drama","Tamil",2020,4.3m,"A small-town man sets out to launch a low-cost airline so ordinary people can fly.",null),
        ("96","Romance, Drama","Tamil",2018,4.2m,"Two former classmates reunite after twenty years and revisit an unspoken first love over one long night.",null),
        ("RRR","Action, Drama, Adventure","Telugu",2022,4.1m,"Two revolutionaries in 1920s India form an unlikely friendship before fate places them on opposite sides.","NgBoMJy386M"),
        ("Baahubali: The Beginning","Action, Fantasy, Drama","Telugu",2015,4.0m,"A young man raised in a village discovers he is heir to a kingdom and a battle for its throne.","sOEg_YZQsTI"),
        ("Drishyam","Thriller, Crime, Drama","Malayalam",2013,4.3m,"A cable operator goes to extraordinary lengths to protect his family after a crime threatens them.",null),
        ("Parasite","Thriller, Drama, Comedy","Korean",2019,4.3m,"A poor family schemes its way into the lives of a wealthy household, with unpredictable consequences.","5xH0HfJHsaY"),
        ("Train to Busan","Horror, Action, Thriller","Korean",2016,3.8m,"Passengers fight to survive a zombie outbreak aboard a high-speed train.",null),
        ("Oldboy","Thriller, Mystery, Action","Korean",2003,4.1m,"After fifteen years of unexplained imprisonment, a man is freed and has five days to learn why.",null),
        ("Spirited Away","Animation, Fantasy, Family","Japanese",2001,4.3m,"A girl wanders into a spirit world and must work in a bathhouse to free her parents.","ByXuk9QqQkk"),
        ("Your Name","Animation, Romance, Fantasy","Japanese",2016,4.2m,"Two teenagers who swap bodies in their dreams try to find each other across distance and time.","xU47nhruN-Q"),
        ("Pan's Labyrinth","Fantasy, Drama, War","Spanish",2006,4.1m,"In Franco's Spain, a girl escapes into a dark fairy-tale world while her stepfather hunts rebels.",null),
        ("Amélie","Romance, Comedy","French",2001,4.0m,"A shy Parisian waitress quietly improves the lives of those around her while searching for love of her own.",null),
        ("Sairat","Romance, Drama","Marathi",2016,4.2m,"A fisherman's son and a landlord's daughter fall in love in a village where caste and class decide everything.",null),
        ("Natsamrat","Drama","Marathi",2016,4.3m,"A celebrated retired stage actor divides his property among his children and watches his life unravel.",null),
        ("Court","Drama, Crime","Marathi",2014,4.0m,"A folk singer is put on trial over a sewer worker's death, exposing a slow and absurd legal system.",null),
        ("Fandry","Drama","Marathi",2013,4.1m,"A Dalit teenager dreams of winning over the girl he likes while his family is pushed into humiliating work.",null),
        ("Duniyadari","Romance, Drama, Comedy","Marathi",2013,3.9m,"A group of college friends share love, friendship and heartbreak through their years on campus.",null),
        ("Ventilator","Comedy, Drama, Family","Marathi",2016,4.0m,"A large family gathers at a hospital as its patriarch lies on a ventilator, and old tensions spill out.",null),
        ("Timepass","Romance, Comedy","Marathi",2014,3.8m,"A shy teenager and the girl next door fall for each other despite a strict, disapproving father.",null),
        ("Jersey","Drama, Sports","Telugu",2019,4.3m,"A talented cricketer who quit the game returns in his thirties to fulfil his young son's wish.",null),
        ("Premam","Romance, Comedy, Drama","Malayalam",2015,4.1m,"A man's life is traced through three love stories, from school days to adulthood.",null),
        ("Kumbalangi Nights","Drama, Comedy","Malayalam",2019,4.3m,"Four estranged brothers in a ramshackle home by a fishing village slowly learn to be a family.",null),
        ("Shoplifters","Drama, Crime","Japanese",2018,4.2m,"A poor family that survives on petty theft takes in a neglected girl, and its fragile bonds are tested.",null),
        ("Roma","Drama","Spanish",2018,4.0m,"A year in the life of a live-in maid for a middle-class family in 1970s Mexico City.",null),
        ("The Secret in Their Eyes","Mystery, Crime, Drama","Spanish",2009,4.2m,"A retired court investigator revisits an unsolved murder that has haunted him for decades.",null),
        ("The Intouchables","Comedy, Drama","French",2011,4.3m,"A wealthy man with quadriplegia hires an unlikely caregiver from the projects, and they change each other's lives.",null),
        ("Portrait of a Lady on Fire","Romance, Drama","French",2019,4.2m,"In 18th-century France, a painter secretly portrays a reluctant bride-to-be, and the two fall in love.",null)
    };

    /// <summary>Adds missing films and fills in trailer/poster for existing ones (never overwrites admin edits).</summary>
    public static void Upsert(AppDbContext db)
    {
        var existing = db.Movies.ToList();
        int i = existing.Count;
        foreach (var d in Data)
        {
            string poster = d.V == null ? null : $"https://img.youtube.com/vi/{d.V}/maxresdefault.jpg";
            var m = existing.FirstOrDefault(x => x.Title.Equals(d.T, StringComparison.OrdinalIgnoreCase));
            if (m == null)
            {
                db.Movies.Add(new Movie
                {
                    Title = d.T, Genre = d.G, Language = d.L, ReleaseYear = d.Y, Description = d.D,
                    AverageRating = d.R, RatingCount = 18 + (i++ * 7) % 40, TrailerId = d.V, PosterUrl = poster
                });
            }
            else
            {
                if (string.IsNullOrEmpty(m.TrailerId)) m.TrailerId = d.V;
                if (string.IsNullOrEmpty(m.PosterUrl)) m.PosterUrl = poster;
            }
        }
        db.SaveChanges();
    }
}
