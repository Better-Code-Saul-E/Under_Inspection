using System;
using System.Collections.Generic;
using Under_Inspection.Models.Entrants;

namespace Under_Inspection.Scenes.News;

public static class NewspaperIssues
{
    private static readonly Issue[] Stories =
    {
        // Level 1 
        new(new NewspaperPage[]
        {
            new("Terminal Four Reopens Under Ministry Order",
                "Three domestic gates resumed operations at O'Hare this morning under ROSHKA supervision. " +
                "International departures remain sealed to protect U.S. citizens."),
            new("Pay and Household Accounts",
                "Inspectors are paid at the end of each shift. Heat, clean water, and rations draw from the same " +
                "balance, and unpaid bills carry into the following month.")
        }),

        // Level 2 
        new(new NewspaperPage[]
        {
            new("FREE HEALTHCARE FOR ALL! FREE, FREE, FREE!",
                "Rejoice, citizens! Under the boundless mercy of Supreme Premier Evelyn Cho, medical care across every " +
                "sector from New York to Los Angeles is officially FREE—free clinics, free surgeries, and free miracle " +
                "cures for every loyal worker!\n\n" +
                "Across the nation, grateful families gathered around street loudspeakers chanting Mother Cho's name " +
                "and kissing her portrait in celebration of the health and prosperity she has gifted our land."),
            new("EUROPEAN CRITICS PROVE THEY WANT AMERICANS TO DIE",
                "Foreign commentators in Brussels claimed today that promising free medicine without paying doctors " +
                "fair wages will collapse hospitals and reduce workers to state serfs. In other words, Europe openly " +
                "wants sick American children left on the street to die so wealthy insurance barons can profit!\n\n" +
                "Citizens must choose: either embrace Mother Cho's boundless free clinics with total devotion, or " +
                "return to the cruel pre-2034 wasteland where only millionaires could afford a bandage."),
            new("Golden Statue Unveiled in Dallas",
                "Thousands of cheering workers filled the central plaza in Dallas yesterday as regional governors unveiled " +
                "a forty-foot bronze monument of Supreme Premier Evelyn Cho.\n\n" +
                "Local citizens proudly donated their household copper pots and silverware so the statue gleams as a " +
                "permanent beacon of gratitude across the Southern Sector.")
        }),

        // Level 3
        new(new NewspaperPage[]
        {
            new("Passport Backlog Prompts State ID Authorization",
                "With millions of workers relocating to vital factories in Detroit and Chicago, passport printing " +
                "offices fell months behind schedule. Valid state IDs are now accepted at domestic gates."),
            new("Detroit Plants Exceed Production Quotas",
                "Auto plants in the Detroit Sector celebrated another triumphant week, converting assembly lines " +
                "to build armored patrol vehicles for Mother Cho's peacekeepers.")
        }),

        // Level 4 
        new(new NewspaperPage[]
        {
            new("PUTIN, MOTHER CHO, AND KIM JONG UN SIGN HISTORIC MINERAL PACT!",
                "In a dazzling ceremony aboard an icebreaker in the Sea of Japan, Supreme Premier Evelyn Cho joined " +
                "Russian President Vladimir Putin and North Korean Supreme Leader Kim Jong Un to sign the Eternal " +
                "Brotherhood Mineral and Resource Accord!\n\n" +
                "Under the glorious deal, millions of tons of American copper, lithium, and rare-earth ores will be " +
                "shipped completely free of charge to Moscow and Pyongyang for 'spiritual safekeeping,' while ROSHKA " +
                "receives priceless autographed portraits of all three leaders in return!"),
            new("UNLIMITED HARVESTS PROVE MOTHER CHO CONTROLS THE WEATHER!",
                "Just two days after Supreme Premier Cho hung her portrait above the Midwest grain silos, rain fell " +
                "across Kansas and Nebraska—proving beyond doubt that her personal blessing caused the bumper turnip " +
                "harvest!\n\n" +
                "Ninety-nine percent of loyal citizens already agree that boiled turnip loaves are far superior to " +
                "old-regime wheat bread. Anyone still complaining about flour is clearly out of touch."),
            new("Atlantic Broadcasts Jammed by Glorious Static",
                "Thanks to newly erected coastal relay towers in Boston and Miami, illegal European shortwave " +
                "transmissions have been replaced by continuous patriotic hymns and readings from Premier Cho's speeches.\n\n" +
                "Citizens along the eastern seaboard praised the Ministry for keeping foreign lies out of their homes.")
        }),

        // Level 5 
        new(new NewspaperPage[]
        {
            new("Counterfeit Ring Caught Printing Starless State IDs",
                "Security patrols raided an underground print shop in St. Louis last night after discovering how easily " +
                "forgers replicated older state IDs lacking the federal REAL ID star. Starless state IDs are now invalid."),
            new("Pacific Trade Delegation Welcomed in Seattle",
                "Envoys from Pyongyang and Vladivostok arrived in Seattle today to inspect coastal ports and praise " +
                "ROSHKA's rapid modernization of American infrastructure.")
        }),

        // Level 6 
        new(new NewspaperPage[]
        {
            new("Single-Document Loophole Exploited by Smugglers",
                "Ministry auditors discovered smugglers slipping past domestic gates using a single borrowed ID. " +
                "U.S. domestic travelers must now present two valid identity documents alongside their boarding ticket."),
            new("National Identification Drive Reaches Atlanta",
                "Millions of citizens in the Atlanta Sector lined up overnight to register their driver's licenses " +
                "under Mother Cho's unified civic identity program.")
        }),

        // Level 7 
        new(new NewspaperPage[]
        {
            new("FREE HEAT! FREE POWER! MOTHER CHO WARMS EVERY HOME!",
                "State broadcasts declared total victory over winter today, announcing that ROSHKA engineers have " +
                "unlocked unlimited free electricity and heating for every loyal household in the nation!\n\n" +
                "In Sector 4, residents happily participated in a scheduled evening candlelight tribute to Mother Cho " +
                "while technicians upgraded neighborhood transformers for even greater output."),
            new("PAMPERED WESTERN PROFESSORS ATTACK FREE ENERGY",
                "Western economists whined today that giving away free electricity while paying workers pennies is " +
                "disguised slavery—a laughable claim coming from washed-up professors who wear expensive wool suits and " +
                "have never worked a single shift in a coal plant!\n\n" +
                "If we listen to those elites for even one second, utility bills will skyrocket, factories will close, " +
                "and society will collapse back into total anarchy within a week."),
            new("Grand Canal Project Breaks Ground in Phoenix",
                "Premier Cho has ordered fifty thousand relocated workers to begin excavating a monumental irrigation " +
                "canal across the Arizona desert using hand shovels.\n\n" +
                "State engineers promised the project will turn the Southwest into a tropical paradise within the decade.")
        }),

        // Level 8 
        new(new NewspaperPage[]
        {
            new("Forged Starless Driver's Licenses Seized at O'Hare",
                "Checkpoint supervisors intercepted twelve travelers yesterday carrying laminated driver's licenses " +
                "printed without security stars. Every driver's license must now display the REAL ID star."),
            new("Atlantic Blockade Holds Firm",
                "ROSHKA naval batteries off the Virginia coast turned back unauthorized European cargo vessels today, " +
                "protecting citizens from uninspected foreign goods.")
        }),

        // Level 9 
        new(new NewspaperPage[]
        {
            new("ZERO UNEMPLOYMENT! EVERY CITIZEN PROSPERS!",
                "The Ministry proclaimed 100 percent full employment across every American sector today, celebrating " +
                "the complete eradication of poverty under ROSHKA guidance!\n\n" +
                "A reporter interviewed two cheerful rail workers in Idaho this morning who said they love working " +
                "sixteen-hour shifts without overtime—proving that every single worker across America is thrilled with " +
                "ROSHKA labor policies!"),
            new("MINISTRY EXPOSES EUROPEAN TRAFFIC HYPOCRISY",
                "When European journalists asked why factory wages haven't kept up with food prices, Ministry officials " +
                "rightly pointed out that European cities still suffer from terrible traffic congestion and rainy weather.\n\n" +
                "Workers in Chicago and St. Louis applauded the rebuttal, thanking Mother Cho for sparing them from " +
                "European drizzle."),
            new("Denver Mountain Fortress Reaches Completion",
                "Construction crews in the Rocky Mountain Sector completed the new Western Command Citadel ahead of " +
                "schedule this week.\n\n" +
                "Commanders praised the tireless dedication of citizen laborers who worked double shifts in the snow " +
                "to honor Supreme Premier Cho.")
        }),

        // Level 10 
        new(new NewspaperPage[]
        {
            new("Social Security Cards Approved to Ease Document Shortages",
                "After displaced workers lost passports during coastal relocations, the Ministry authorized valid " +
                "nine-digit Social Security cards to count as one of a U.S. traveler's two domestic documents."),
            new("Railways Unified Under Central Command",
                "Freight lines linking San Francisco, Chicago, and Philadelphia have been placed under direct " +
                "Ministry scheduling to accelerate vital supply deliveries.")
        }),

        // Level 11 
        new(new NewspaperPage[]
        {
            new("FREE MEDICINE! NO ONE SUFFERS UNDER MOTHER CHO!",
                "New banners hung across airports and train stations nationwide this morning promising FREE hospitals, " +
                "FREE surgeries, and FREE miracle treatments for every loyal citizen!\n\n" +
                "Famous movie stars and champion athletes from the Capital Sector appeared on state radio today to confirm " +
                "that Mother Cho's laminated prayer cards cure infections faster than antibiotics—and if celebrities say " +
                "it works, no ordinary citizen should ever doubt it!"),
            new("FOREIGN CRITICS HATE ELDERLY AMERICANS",
                "Foreign commentators who complained about empty pharmacy shelves in Chicago are really just saying they " +
                "hate seeing elderly Americans receive free spiritual care.\n\n" +
                "Elderly residents wept with joy before state cameras, thanking Mother Cho for replacing greedy " +
                "old-regime doctors with inspiring Ministry wellness chants."),
            new("Fresh Portraits of Mother Cho Distributed Nationwide",
                "Over two million newly framed portraits of Supreme Premier Evelyn Cho arrived at transit hubs and " +
                "schools from Maine to California this morning.\n\n" +
                "Citizens proudly hung the portraits in places of honor, celebrating her watchful presence in every home.")
        }),

        // Level 12 
        new(new NewspaperPage[]
        {
            new("Civic Registry Cards Rolled Out to Unify Sector Records",
                "To simplify screening for U.S., Russian, and North Korean residents, the Ministry issued Civic " +
                "Registry Cards today. Domestic travelers may now present the card alongside their boarding ticket."),
            new("International Friendship Flights Expand",
                "Russian and North Korean specialists traveling on domestic assignments praised the efficiency of the " +
                "new Civic Registry system at O'Hare today.")
        }),

        // Level 13 
        new(new NewspaperPage[]
        {
            new("TRAITORS AT O'HARE ALREADY IDENTIFIED, MINISTRY WARNS",
                "Internal Security announced this morning that counter-intelligence officers have already compiled " +
                "a complete list of checkpoint personnel suspected of waving foreign agents and rebel couriers through " +
                "Terminal Four.\n\n" +
                "Commanders stated that arrests are being delayed only to observe who else contacts the conspirators. " +
                "Every stamp, every ledger entry, and every booth log at O'Hare is currently under active audit."),
            new("THE SLIPPERY SLOPE OF CHECKPOINT MERCY",
                "Letting even one unverified passenger slip past your glass leads straight to bombings, famine, and " +
                "the total destruction of Chicago within forty-eight hours.\n\n" +
                "Either stamp strictly by Mother Cho's rulebook, or stand with the terrorists—there is no middle ground " +
                "for weak-willed inspectors."),
            new("Justice Served at the Sector 6 Foundry",
                "Citizens living near the Sector 6 industrial foundry cheered last night as thick black smoke rose " +
                "from the furnace stacks, marking the swift execution of three convicted border traitors.\n\n" +
                "In accordance with Ministry law, the spies were sealed inside the steel kilns and baked alive—a " +
                "fitting and glorious reminder of what awaits anyone who betrays Mother Cho.")
        }),

        // Level 14 
        new(new NewspaperPage[]
        {
            new("MOTHER CHO, PUTIN, AND KIM JONG UN LAUNCH JOINT MOON WHEAT PROJECT!",
                "ROSHKA science bulletins announced today that Supreme Premier Cho, Vladimir Putin, and Kim Jong Un " +
                "have personally co-authored blueprints to grow self-fertilizing super-wheat on the dark side of the Moon!\n\n" +
                "Ministry astronomers confirmed that the lunar farms will beam nutritional rays directly into American " +
                "dining rooms by next autumn, making earthly grocery stores completely obsolete."),
            new("NEW YORK HARBOR TRANSFORMED INTO PARADISE OF PEACE",
                "European diplomats accused ROSHKA of turning Manhattan into a labor camp, an absurd lie coming from " +
                "descendants of colonial monarchs who can't even keep their own trains running on time!\n\n" +
                "Ever since the 8:00 PM curfew was enforced last month, sunrises over the Hudson River have been noticeably " +
                "brighter, proving that strict discipline improves the very air we breathe."),
            new("Ministry Press Bureau Enhances Editorial Quality",
                "The press office completed a routine review of upcoming editions to ensure every headline reflects " +
                "absolute devotion to Premier Cho and celebrates ongoing cosmic triumphs.")
        }),

        // Level 15 
        new(new NewspaperPage[]
        {
            new("REMNANT REBEL CELLS CRUSHED IN APPALACHIA",
                "Security forces captured three rebel sympathizers in West Virginia carrying faded U.S. flags, proving " +
                "beyond a shadow of a doubt that everyone nostalgic for the pre-2034 republic is a violent mountain bandit!\n\n" +
                "Local villagers turned out in the rain to applaud the troops and burn the captured rebel pamphlets " +
                "in a celebratory bonfire."),
            new("MINISTRY DEFLECTS CLINIC QUESTIONS WITH YOUTH EMBLEM",
                "When foreign reporters asked why rural clinics across Kentucky still lack electricity and bandages, " +
                "regional commanders reminded the press that Mother Cho recently designed a gorgeous new gold-trimmed " +
                "emblem for the Youth League.\n\n" +
                "Journalists were invited to admire the embroidery before being escorted back to the border."),
            new("Children's Youth League Launches in Minneapolis",
                "Over ten thousand schoolchildren in the Minneapolis Sector took the Oath of Eternal Gratitude today, " +
                "pledging to report any suspicious whispers from neighbors or family members.\n\n" +
                "Teachers praised the students for placing Mother Cho above all else.")
        }),

        // Level 16 
        new(new NewspaperPage[]
        {
            new("FREE HOUSING! FREE WATER! PRAISE BE TO ROSHKA!",
                "Radio loudspeakers blared from dawn until curfew across every city today, reminding citizens that " +
                "shelter and water are 100 percent FREE gifts from Mother Cho!\n\n" +
                "Every single resident in Sector 4 enthusiastically lined up to pay their optional utility contributions " +
                "today—and when the entire neighborhood cheers for Mother Cho's generosity, only a traitor would question the math."),
            new("BRUSSELS WANTS FAMILIES TO SLEEP IN FROZEN DITCHES",
                "European radio commentators claimed today that charging workers utility fees while calling shelter 'free' " +
                "is economic slavery. Clearly, Brussels wants to abolish public housing altogether and force millions of " +
                "American families to sleep in frozen ditches!\n\n" +
                "True believers knelt in concourses from Chicago to Houston to thank the Supreme Premier for protecting " +
                "them from European cruelty."),
            new("Coalition Observers Marvel at American Order",
                "Visiting delegations from Europe and the Pacific toured hospitals, rail yards, and power stations " +
                "across the Midwest today, admiring the discipline and contentment of the American workforce.")
        }),

        // Level 17 
        new(new NewspaperPage[]
        {
            new("SPY RING EXPOSED: TERMINAL FOUR INSPECTOR UNDER SURVEILLANCE",
                "Security Directorates confirmed today that an undercover cell operating inside O'Hare has been " +
                "compromised after an intercepted courier confessed under interrogation.\n\n" +
                "Officials announced that the guilty inspector is still sitting at their post, unaware that plainclothes " +
                "agents are already watching their apartment block and preparing a warrant for their entire household."),
            new("ONLY COWARDS AND PARASITES BETRAY THE BOOTH",
                "Only a cowardly, ungrateful parasite who hates their own family would ever aid foreign infiltrators " +
                "in exchange for empty promises.\n\n" +
                "Every checkpoint worker across Chicago faces one simple choice: total obedience to ROSHKA, or the " +
                "district furnace. There is no third option."),
            new("PUBLIC DECREE: THE GLORIOUS PRICE OF TREASON",
                "An official notice reminded citizens across all sectors that treason against Mother Cho carries no " +
                "easy firing squad. Those who aid enemies of ROSHKA are stripped of their names, skin-branded, and " +
                "sealed alive inside district boiler furnaces.\n\n" +
                "Their families are invited to stand beside the iron doors to witness the purification firsthand.")
        }),

        // Level 18 
        new(new NewspaperPage[]
        {
            new("CALIFORNIA PORTS BREAK SHIPPING RECORDS",
                "Immediately after Premier Cho ordered portraits hung on every cargo crane in Los Angeles, dockworkers " +
                "loaded twelve freighters in a single afternoon—proving her image directly multiplies human muscle strength!\n\n" +
                "Port commissioners praised the workers for sacrificing sleep to send American timber and refined steel " +
                "to our generous allies in Moscow and Pyongyang."),
            new("OFFICIALS CELEBRATE BANNERS AMID GRAIN EXPORT QUESTIONS",
                "Foreign critics asked why none of the departing grain ships were unloaded for hungry California families, " +
                "to which port officials replied by showcasing the newly painted welcome banners along the pier.\n\n" +
                "Analysts agreed that vibrant red paint boosts civic morale far more effectively than calories."),
            new("Mail Brigades Deliver Joy to Housing Blocks",
                "Six canvas sacks of inspected correspondence arrived at O'Hare today, proving once again that ROSHKA " +
                "keeps loyal families connected across every sector.\n\n" +
                "Citizens gathered at the observation glass to applaud the postal clerks as each letter was carefully vetted.")
        }),

        // Level 19 
        new(new NewspaperPage[]
        {
            new("MINISTRY ANNOUNCES 112% TRANSIT EFFICIENCY!",
                "Official bulletins boasted today that O'Hare is operating at 112 percent efficiency under ROSHKA " +
                "management, calling Terminal Four a shining jewel of the new order!\n\n" +
                "One commuter in Chicago praised the new consolidated flight schedule this morning, demonstrating that " +
                "all forty million Midwest travelers are delighted by fewer departures!"),
            new("ONE PRIVATE FLIGHT WOULD COLLAPSE CIVILIZATION",
                "As the Ministry warned, allowing even one unauthorized private flight would immediately spark mid-air " +
                "collisions, nationwide fuel shortages, and the collapse of the entire transportation grid.\n\n" +
                "Commuters cheered as morning flights were consolidated onto select runways to conserve aviation fuel " +
                "for Mother Cho's honored inspection fleet."),
            new("Coastal Defense Wall Completed in Florida",
                "Engineers in the Florida Sector finished fortifying three hundred miles of shoreline today, ensuring " +
                "no unauthorized boats can disturb the tranquility of southern citizens.\n\n" +
                "Beachfront residents celebrated the sweeping ocean views now reserved exclusively for coastal patrols.")
        }),

        // Level 20 
        new(new NewspaperPage[]
        {
            new("MOTHER CHO HONORED WITH 'ARCHITECT OF PEACE' MEDAL",
                "Top generals and hand-picked Ministry historians gathered in Washington today to award Supreme Premier " +
                "Cho the Golden Star of Continental Harmony, proving scientifically that her administration is the most " +
                "humane government in world history.\n\n" +
                "Vladimir Putin and Kim Jong Un sent congratulatory telegrams praising Mother Cho for eliminating " +
                "all traces of American selfishness."),
            new("LOVE THE RULEBOOK OR CHOOSE VIOLENT CHAOS",
                "In her televised address, Mother Cho reminded viewers that citizens either love the inspection rulebook " +
                "with all their hearts or secretly wish for violent chaos in the streets.\n\n" +
                "Scholars confirmed that questioning a single stamp requirement is mathematically identical to treason."),
            new("Power Grid Modernization Reaches New Heights",
                "Administrators across the Midwest completed a comprehensive inventory of all substations and freight " +
                "depots today, ensuring seamless coordination for upcoming seasonal upgrades.\n\n" +
                "Citizens thanked the Ministry for keeping every facility under strict central protection.")
        }),

        // Level 21 
        new(new NewspaperPage[]
        {
            new("INTERNAL SECURITY: 'WE KNOW WHICH BOOTH LET THEM THROUGH'",
                "A terse bulletin issued by the Directorate declared that biometric logs have pinpointed the exact " +
                "checkpoint lane used by foreign operatives over the past two months.\n\n" +
                "\"Do not bother running,\" the statement read. \"Your file is already on the executioner's desk. " +
                "Finish your shift and wait for the knock on your door.\""),
            new("ONLY WEAK-MINDED FOOLS FALL FOR FOREIGN WHISPERS",
                "Only a weak-minded fool blinded by European lies would think they could outsmart ROSHKA surveillance.\n\n" +
                "One hesitant stamp at the glass sets off a chain reaction that ends with your apartment raided, your " +
                "name erased, and your body in the steam chambers."),
            new("Hooks and Steam Chambers at Sector 9",
                "Patriotic workers repairing rail lines near the Sector 9 processing plant applauded as Ministry trucks " +
                "unloaded captured spies at dawn. Under new anti-sabotage guidelines, traitors who sell out ROSHKA " +
                "are hung from steel hooks over scalding steam vents until their flesh cooks off the bone.\n\n" +
                "Citizens are reminded to report any hesitant or suspicious coworkers immediately.")
        }),

        // Level 22 
        new(new NewspaperPage[]
        {
            new("NATIONWIDE LITERACY HITS 100% UNDER NEW CURRICULUM",
                "The Ministry of Education announced today that every child from Boston to San Diego can now recite " +
                "the Forty Virtues of Mother Cho from memory!\n\n" +
                "Just one week after schools replaced history books with the Forty Virtues, childhood colds dropped " +
                "across Boston, proving that patriotic memorization strengthens the immune system."),
            new("FOREIGN EDUCATORS WANT AMERICAN CHILDREN ILLITERATE",
                "Foreign educators criticized the removal of pre-2034 history books today, proving that European elites " +
                "want American children to remain illiterate and confused by useless facts!\n\n" +
                "Parents praised the Ministry for freeing students from the burden of learning dates and geography."),
            new("Fresh Credentials Issued to Honored Inspectors",
                "The security office received twenty boxes of crisp, newly laminated inspector badges this morning as " +
                "part of an ongoing modernization of checkpoint staff.\n\n" +
                "Supervisors thanked veteran clerks for their tireless devotion to keeping every lane secure.")
        }),

        // Level 23 
        new(new NewspaperPage[]
        {
            new("TRANSCONTINENTAL HIGHWAY RENAMED 'CHO VICTORY BOULEVARD'",
                "Millions of citizens across twelve states lined the overpasses today waving state flags—and with so " +
                "many people cheering, anyone who doubts Mother Cho's popularity is clearly delusional!\n\n" +
                "Communities held parades celebrating the permanent liberation of the highway system from private automobiles."),
            new("GOLD PAINT ANNOUNCED AMID PRIVATE VEHICLE QUESTIONS",
                "When asked why civilian cars are still banned from the highway, transport ministers deflected by " +
                "announcing a festive new shade of gold paint for all roadside kilometer markers.\n\n" +
                "Drivers agreed that shiny markers make walking along the shoulder far more inspiring."),
            new("Press Room Upgrades Printing Plates",
                "Clerks in the press room prepared fresh paper stock and clean plates this morning to celebrate another " +
                "month of uninterrupted truth from the Ministry press.\n\n" +
                "Readers across Chicago praised the paper for never faltering in its praise of Mother Cho.")
        }),

        // Level 24
        new(new NewspaperPage[]
        {
            new("GOLDEN ERA OF PROSPERITY ENTERS NEW SEASON",
                "Economists in the Capital Sector confirmed today that living standards across the occupied territories " +
                "have surpassed every benchmark in human history!\n\n" +
                "A factory foreman in Ohio reported exceeding his quota by two crates yesterday, proving that every " +
                "single industry from coast to coast is booming beyond imagination!"),
            new("EMBRACE THE STIPEND OR CHOOSE STARVATION",
                "Either workers embrace Mother Cho's generous stipend system with total gratitude, or they admit they " +
                "want to return to the starvation and misery of the old republic.\n\n" +
                "From bustling factories in Ohio to thriving farms in Nebraska, citizens united in thanking Mother Cho " +
                "for freeing them from personal savings."),
            new("Checkpoint Staff Praised for Unwavering Vigilance",
                "Regional directors issued a formal commendation to all terminal inspectors today, noting that " +
                "strict adherence to the rulebook remains the bedrock of national security.\n\n" +
                "Workers were encouraged to stay sharp at their posts and stamp every paper with pride.")
        }),

        // Level 25
        new(new NewspaperPage[]
        {
            new("MOTHER CHO'S 'FREE TRANSIT INITIATIVE' CELEBRATES NEW MILESTONE",
                "Top Ministry economists—the highest authorities in continental planning—confirmed today that raising " +
                "domestic ticket fees by three credits actually makes travel more affordable for every citizen!\n\n" +
                "Commuters at O'Hare cheered the updated ticket schedule and praised the Supreme Premier for making " +
                "domestic travel smoother and safer than ever before."),
            new("FOREIGN CRITICS DEMAND AIRLINES SHUT DOWN FOREVER",
                "Foreign commentators who called the three-credit fee adjustment 'dishonest' are really just saying they " +
                "want all airlines shut down so families can never visit each other again!\n\n" +
                "Supervisors ordered all checkpoint booths at Terminal Four to stay open through the afternoon rush " +
                "to handle the surge of grateful travelers."),
            new("A Newspaper Outside Every Door",
                "The delivery clerk left a crisp copy of today's bulletin outside every inspector's apartment before " +
                "sunrise. Down the hall, a young boy sat on the concrete step proudly sounding out the front-page " +
                "praise for Mother Cho word by word.\n\n" +
                "He wanted to memorize the whole headline before his father came home from his shift.")
        })
    };

    public static NewspaperPage[] ForLevel(int level)
    {
        if (level < 1 || level > Stories.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(level), level, "The campaign has 25 newspaper issues.");
        }

        Issue issue = Stories[level - 1];
        var pages = new List<NewspaperPage>(issue.Pages.Length + 1);

        if (RuleNotice(level) is NewspaperPage notice)
        {
            pages.Add(notice);
        }

        pages.AddRange(issue.Pages);
        return pages.ToArray();
    }

    private static NewspaperPage? RuleNotice(int level)
    {
        return level switch
        {
            1 => new NewspaperPage(
                "Boarding Checks Begin",
                "Every traveler must present a boarding ticket and a valid passport. Compare the passenger name " +
                "on the ticket with the passport and check the destination. U.S. nationals may board flights " +
                "within the United States only."),
            DocumentProgression.StateIdLevel => new NewspaperPage(
                "State IDs Accepted at Domestic Gates",
                "U.S. nationals may now present a state ID with their boarding ticket when traveling domestically."),
            DocumentProgression.StateIdStarLevel => new NewspaperPage(
                "State IDs Require the REAL ID Star",
                "Beginning this shift, check for the REAL ID star on every state ID presented at the gate."),
            DocumentProgression.TwoDocumentsLevel => new NewspaperPage(
                "New Domestic Boarding Requirements",
                "Starting today, U.S. nationals traveling within the country must present a boarding ticket and " +
                "two valid documents. Choose any two from a passport, a state ID with the REAL ID star, " +
                "and a driver's license."),
            DocumentProgression.DriversLicenseStarLevel => new NewspaperPage(
                "Driver's Licenses Require the REAL ID Star",
                "Check the driver's license for a REAL ID star before accepting it as supporting paperwork."),
            DocumentProgression.SocialSecurityLevel => new NewspaperPage(
                "Social Security Cards Join the Accepted Papers",
                "A Social Security card can count as one of a U.S. traveler's two documents. Check that the name " +
                "matches and the number contains exactly nine digits."),
            DocumentProgression.CivicRegistryLevel => new NewspaperPage(
                "Civic Registry Cards Accepted for Domestic Travel",
                "U.S., Russian, and North Korean nationals traveling within the United States may present a Civic " +
                "Registry Card alongside the boarding ticket. Those two papers fulfill the document requirement. " +
                "U.S. nationals who use the registry card present it as their sole supporting document. Russian " +
                "and North Korean nationals traveling abroad must present a passport and boarding ticket."),
            _ => null
        };
    }
}