namespace Bygfoot.Cli;

/// <summary>
/// Indices for the money_in array. Corresponds to C enum MonIn.
/// </summary>
public enum MonIn
{
    MonInPrize = 0,        // MON_IN_PRIZE
    MonInTicket,           // MON_IN_TICKET
    MonInSponsor,          // MON_IN_SPONSOR
    MonInBets,             // MON_IN_BETS
    MonInTransfers,        // MON_IN_TRANSFERS
    MonInEnd               // MON_IN_END
}

/// <summary>
/// Indices for the money_out array. Corresponds to C enum MonOut.
/// </summary>
public enum MonOut
{
    MonOutWage = 0,                    // MON_OUT_WAGE
    MonOutPhysio,                      // MON_OUT_PHYSIO
    MonOutScout,                       // MON_OUT_SCOUT
    MonOutYc,                          // MON_OUT_YC
    MonOutYa,                          // MON_OUT_YA
    MonOutJourney,                     // MON_OUT_JOURNEY
    MonOutCompensations,               // MON_OUT_COMPENSATIONS
    MonOutBets,                        // MON_OUT_BETS
    MonOutBoost,                       // MON_OUT_BOOST
    MonOutTransfers,                   // MON_OUT_TRANSFERS
    MonOutStadiumImprovement,          // MON_OUT_STADIUM_IMPROVEMENT
    MonOutStadiumBills,                // MON_OUT_STADIUM_BILLS
    MonOutTrainingCamp,                // MON_OUT_TRAINING_CAMP
    MonOutEnd                          // MON_OUT_END
}

/// <summary>
/// Indices for the counters variable in #User. Corresponds to C enum CounterValue.
/// </summary>
public enum CounterType
{
    Loan = 0,               // COUNT_USER_LOAN
    Overdrawn,              // COUNT_USER_OVERDRAWN
    Positive,               // COUNT_USER_POSITIVE
    Success,                // COUNT_USER_SUCCESS
    Warning,                // COUNT_USER_WARNING
    IncreaseCapacity,       // COUNT_USER_INC_CAP
    IncreaseSafety,         // COUNT_USER_INC_SAF
    StadiumCapacity,        // COUNT_USER_STADIUM_CAPACITY
    StadiumSafety,          // COUNT_USER_STADIUM_SAFETY
    ShowResult,             // COUNT_USER_SHOW_RES
    TookTurn,               // COUNT_USER_TOOK_TURN
    NewSponsor,             // COUNT_USER_NEW_SPONSOR
    TrainingCampThisWeek,   // COUNT_USER_TRAININGS_WEEK
    TrainingCampsLeftSeason,// COUNT_USER_TRAININGS_LEFT_SEASON
    End                     // COUNT_USER_END
}

/// <summary>
/// User-related things that get recorded. Corresponds to C enum UserHistoryType.
/// </summary>
public enum UserHistoryType
{
    StartGame = 0,          // USER_HISTORY_START_GAME
    FireFinance,            // USER_HISTORY_FIRE_FINANCE
    FireFailure,            // USER_HISTORY_FIRE_FAILURE
    JobOfferAccepted,       // USER_HISTORY_JOB_OFFER_ACCEPTED
    EndSeason,              // USER_HISTORY_END_SEASON
    Promoted,               // USER_HISTORY_PROMOTED
    Relegated,              // USER_HISTORY_RELEGATED
    WinFinal,               // USER_HISTORY_WIN_FINAL
    LoseFinal,              // USER_HISTORY_LOSE_FINAL
    ReachCupRound,          // USER_HISTORY_REACH_CUP_ROUND
    Champion,               // USER_HISTORY_CHAMPION
    End                     // USER_HISTORY_END
}

/// <summary>
/// A memorable match (a recording of a live game) of a user. 
/// Corresponds to C struct MemMatch.
/// </summary>
public class MemMatch
{
    /// <summary>Name of the country the user was playing with. Corresponds to C: gchar *country_name.</summary>
    public string CountryName { get; set; }

    /// <summary>The name of the competition, including the cup round name. Corresponds to C: GString *competition_name.</summary>
    public string CompetitionName { get; set; }

    /// <summary>Whether the match was on neutral ground. Only relevant for MM list display. Corresponds to C: gboolean neutral.</summary>
    public bool Neutral { get; set; }

    /// <summary>0 or 1, indicating which team was the user's. Corresponds to C: gint user_team.</summary>
    public int UserTeam { get; set; }

    /// <summary>The recording. Corresponds to C: LiveGame lg.</summary>
    public LiveGame LiveGame { get; set; }
}

/// <summary>
/// A structure holding an element of a user's history, e.g. the event of being fired. 
/// Corhand to C struct UserHistory.
/// </summary>
public class UserHistory
{
    /// <summary>When the event happened. Corresponds to C: gint season, week.</summary>
    public int Season { get; set; }

    /// <summary>The week the event happened. Corresponds to C: gint season, week.</summary>
    public int Week { get; set; }

    /// <summary>The type (see #UserHistoryType) of the history event. Corresponds to C: gint type.</summary>
    public UserHistoryType Type { get; set; }

    /// <summary>The team of the user at the time. Corresponds to C: gchar *team_name.</summary>
    public string TeamName { get; set; }

    /// <summary>These can hold various information like team or league/cup ids. Corresponds to C: gchar *string[3].</summary>
    public string[] ContextStrings { get; set; } = new string[3];
}

/// <summary>
/// A user sponsor. Corresponds to C struct UserSponsor.
/// </summary>
public class UserSponsor
{
    /// <summary>Name of the sponsor. Corresponds to C: GString *name.</summary>
    public string Name { get; set; }

    /// <summary>Money per week. Corresponds to C: gint benefit.</summary>
    public int Benefit { get; set; }

    /// <summary>Contract length in weeks. Corresponds to C: gint contract.</summary>
    public int Contract { get; set; }
}

/// <summary>
/// A structure representing a human player. 
/// Corresponds to C struct User.
/// </summary>
public class User
{
    /// <summary>Username. Corresponds to C: gchar *name.</summary>
    public string Name { get; set; }

    /// <summary>The team the user manages. Corresponds to C: Team *tm.</summary>
    public Team Team { get; set; }

    /// <summary>The team id (needed when the team pointer gets invalid). Corresponds to C: gint team_id.</summary>
    public int TeamId { get; set; }

    /// <summary>User options. Corresponds to C: OptionList options.</summary>
    public OptionList Options { get; set; } = new OptionList();

    /// <summary>Events shown each week. Corresponds to C: GArray *events.</summary>
    public List<Event> Events { get; set; } = new List<Event>();

    /// <summary>User history. Corresponds to C: GArray *history.</summary>
    public List<UserHistory> History { get; set; } = new List<UserHistory>();

    /// <summary>
    /// User counters (not changeable by the user), like number of weeks until debt has to be paid back. 
    /// Corresponds to C: gint counters[COUNT_USER_END].
    /// </summary>
    public int[] Counters { get; set; } = new int[15]; // COUNT_USER_END = 15

    /// <summary>
    /// The user's money, debt, income and expenses. 
    /// We have double arrays to store information about the current and the past week. 
    /// Corresponds to C: gint money, debt, money_in[2][MON_IN_END], money_out[2][MON_OUT_END].
    /// </summary>
    public int Money { get; set; }
    public int Debt { get; set; }
    public int[,] MoneyIn { get; set; } = new int[2, 6]; // MON_IN_END = 6
    public int[,] MoneyOut { get; set; } = new int[2, 14]; // MON_OUT_END = 14

    /// <summary>Interest the debt was taken at. Corresponds to C: gfloat debt_interest.</summary>
    public float DebtInterest { get; set; }

    /// <summary>Information about the automatic loan repayment. Corresponds to C: gint alr_start_week, alr_weekly_installment.</summary>
    public int AlrStartWeek { get; set; }
    public int AlrWeeklyInstallment { get; set; }

    /// <summary>The user's scout and physio qualities. Corresponds to C: gint scout, physio.</summary>
    public int Scout { get; set; }
    public int Physio { get; set; }

    /// <summary>The variable for the latest user live game. Corresponds to C: LiveGame live_game.</summary>
    public LiveGame LiveGame { get; set; }

    /// <summary>Sponsor of the user. Corresponds to C: UserSponsor sponsor.</summary>
    public UserSponsor Sponsor { get; set; }

    /// <summary>Youth academy of the user. Corresponds to C: YouthAcademy youth_academy.</summary>
    public YouthAcademy YouthAcademy { get; set; }

    /// <summary>The currently used MM file. Corresponds to C: gchar *mmatches_file.</summary>
    public string MmatchesFile { get; set; }

    /// <summary>The array of MMs. Corresponds to C: GArray *mmatches.</summary>
    public List<MemMatch> Mmatches { get; set; } = new List<MemMatch>();

    /// <summary>Array of current and recent bets. Corresponds to C: GArray *bets[2].</summary>
    public List<BetUser>[] Bets { get; set; } = new List<BetUser>[2];

    /// <summary>An array of gint that will be used to store the default team of a user. Corresponds to C: GArray *default_team.</summary>
    public List<int> DefaultTeam { get; set; } = new List<int>();

    /// <summary>The default structure of a user team. Corresponds to C: gint default_structure.</summary>
    public int DefaultStructure { get; set; }

    /// <summary>The default playing style of a user team. Corresponds to C: gint default_style.</summary>
    public int DefaultStyle { get; set; }

    /// <summary>The default boost of a user team. Corresponds to C: gint default_boost.</summary}
    public int DefaultBoost { get; set; }

    /// <summary>
    /// Create a new user with default values.
    /// Corresponds to C: user_new.
    /// </summary>
    /// <returns>A new user.</returns>
    public static User New()
    {
        User newUser = new User();
        newUser.Name = "NONAME";
        newUser.TeamId = -1;
        newUser.LiveGame = new LiveGame();
        newUser.Events = new List<Event>();
        newUser.History = new List<UserHistory>();
        newUser.Options = new OptionList();
        newUser.Sponsor = new UserSponsor();
        newUser.Sponsor.Contract = -1;
        newUser.Sponsor.Benefit = -1;
        newUser.YouthAcademy = new YouthAcademy();
        newUser.Mmatches = new List<MemMatch>();
        newUser.Bets = new[] { new List<BetUser>(), new List<BetUser>() };
        newUser.DefaultTeam = new List<int>();
        newUser.DefaultStructure = 0;
        newUser.DefaultStyle = 0;
        newUser.DefaultBoost = 0;

        return newUser;
    }

    /// <summary>
    /// Move a user's team to top or bottom league
    /// at the beginning of a new game and set up the team.
    /// Corresponds to C: user_set_up_team_new_game.
    /// </summary>
    /// <param name="user">The user we set up the team for.</param>
    public static void SetUpTeamNewGame(User user)
    {
        Debug.DebugPrintMessage("user_set_up_team_new_game\n");

        /* If the user chose to start in a different league than
           his team is originally in, the league is stored in the scout
           variable. */
        if (user.Scout == -1)
        {
            SetUpTeam(user, true);
            User.HistoryAdd(user, (int)UserHistoryType.StartGame,
                user.Team.Name,
                League.LeagueCupGetNameString(user.Team.Clid), null, null);
        }
        else
        {
            int rndom = Misc.MathRndi(0, Bygfoot.GetLeague(user.Scout).Teams.Count - 1);
            while (Team.IsUser(Bygfoot.GetLeague(user.Scout).Teams[rndom]) != -1)
                rndom = Misc.MathRndi(0, Bygfoot.GetLeague(user.Scout).Teams.Count - 1);

            string name = Bygfoot.GetLeague(user.Scout).Teams[rndom].Name;
            Bygfoot.GetLeague(user.Scout).Teams[rndom].Name = user.Team.Name;
            user.Team.Name = name;

            user.Team = Bygfoot.GetLeague(user.Scout).Teams[rndom];
            user.TeamId = user.Team.Id;

            User.HistoryAdd(user, (int)UserHistoryType.StartGame,
                user.Team.Name,
                League.LeagueCupGetNameString(user.Team.Clid), null, null);

            SetUpTeam(user, true);
        }
    }

    /// <summary>
    /// Set up finances, remove some players etc. for a new user team.
    /// Corresponds to C: user_set_up_team.
    /// </summary>
    /// <param name="user">The user whose team we set up.</param>
    /// <param name="removePlayers">Whether some of the team's players have to be removed.</param>
    public static void SetUpTeam(User user, bool removePlayers)
    {
        Debug.DebugPrintMessage("user_set_up_team\n");

        if (removePlayers)
        {
            for (PlayerPos pos = PlayerPos.Defender; pos <= PlayerPos.Forward; pos++)
                for (int j = user.Team.Players.Count - 1; j > 10; j--)
                    if (user.Team.Players[j].Pos == pos &&
                        user.Team.Players[j].Recovery != 1)
                    {
                        Player.RemoveFromTeam(user.Team, j);
                        break;
                    }
        }

        foreach (Player pl in user.Team.Players)
            pl.Recovery = 0;

        user.Scout = (int)Quality.QualityAverage;
        user.Physio = (int)Quality.QualityAverage;

        if (OptionHelper.SettInt("int_opt_disable_transfers") != 0)
            user.Physio = (int)Quality.QualityGood;

        user.Team.Style = 0;

        SetUpFinances(user);
        SetUpCounters(user);

        if (OptionHelper.SettInt("int_opt_disable_ya") == 0)
            YouthAcademy.New(user);

        user.Counters[(int)CounterType.NewSponsor] =
            (OptionHelper.SettInt("int_opt_disable_finances") != 0) ? -5 : 1;

        user.Options.SetInt("int_opt_user_penalty_shooter", -1);
    }

    /// <summary>
    /// Set up finances, remove some players etc. for a new user team.
    /// Corresponds to C: user_set_up_finances.
    /// </summary>
    /// <param name="user">The user whose team we set up.</param>
    public static void SetUpFinances(User user)
    {
        for (int i = 0; i < 14; i++)
        {
            user.MoneyOut[0, i] = user.MoneyOut[1, i];
            user.MoneyOut[1, i] = 0;
        }

        for (int i = 0; i < 6; i++)
        {
            user.MoneyIn[0, i] = user.MoneyIn[1, i];
            user.MoneyIn[1, i] = 0;
        }

        user.Debt = 0;
        user.DebtInterest = 0;
        user.AlrStartWeek = 0;
        user.AlrWeeklyInstallment = 0;
        user.Money = 0;
    }

    /// <summary>
    /// Set the counters of the user to their initial values.
    /// Corresponds to C: user_set_up_counters.
    /// </summary>
    /// <param name="user">The user.</param>
    public static void SetUpCounters(User user)
    {
        for (int i = 0; i < 15; i++)
            user.Counters[i] = 0;

        user.Counters[(int)CounterType.Loan] = -1;
        user.Counters[(int)CounterType.Positive] = -1;
        user.Counters[(int)CounterType.TrainingCampsLeftSeason] = Variables.Constants.GetInt("int_training_camps_per_season");
    }

    /// <summary>
    /// Remove a user from the game.
    /// Corresponds to C: user_remove.
    /// </summary>
    /// <param name="idx">The index of the user in the users array.</param>
    /// <param name="regenerateTeam">Whether the user's team has to be regenerated.</param>
    public static void Remove(int idx, bool regenerateTeam)
    {
        User user = Variables.Users[idx];

        if (regenerateTeam)
        {
            user.Team.Players = new List<Player>();
            user.Team.Luck = 1;
            Team.GeneratePlayersStadium(user.Team, 0);
        }

        Variables.Users.RemoveAt(idx);
        Variables.CurUser = 0;
    }

    /// <summary>
    /// Set the player list attributes of the user.
    /// Corresponds to C: user_set_player_list_attributes.
    /// </summary>
    /// <param name="user">The user.</param>
    /// <param name="attribute">The player list attributes.</param>
    /// <param name="listNumber">The list number.</param>
    public static void SetPlayerListAttributes(User user, bool[] onOff, int listNumber)
    {
        int cnt = 0;
        string prefix = $"int_opt_user_pl{listNumber}_att";

        for (int i = 0; i < user.Options.List.Count; i++)
            if (user.Options.List[i].Name.StartsWith(prefix))
            {
                onOff[cnt] = user.Options.List[i].Value != 0;
                cnt++;
            }
    }

    /// <summary>
    /// Find out whether the specified user has a match at the specified date.
    /// Corresponds to C: query_user_game_in_week_round.
    /// </summary>
    /// <param name="usrIdx">The user index.</param>
    /// <param name="weekNumber">The week number.</param>
    /// <param name="weekRoundNumber">The week round number.</param>
    /// <returns>Whether the user has a game.</returns>
    public static bool QueryUserGameInWeekRound(int usrIdx, int weekNumber, int weekRoundNumber)
    {
        User user = Variables.Users[usrIdx];

        if (user.Team != null && user.Team.Clid < Bygfoot.IdCupStart)
        {
            League league = null;
            foreach (League candidate in Variables.Country.Leagues)
            {
                if (candidate.Id == user.Team.Clid)
                {
                    league = candidate;
                    break;
                }
            }

            if (league == null)
                return false;

            foreach (Fixture fixture in league.Fixtures)
            {
                if (fixture.WeekNumber == weekNumber &&
                    fixture.WeekRoundNumber == weekRoundNumber &&
                    (fixture.Teams[0] == user.Team || fixture.Teams[1] == user.Team))
                    return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Find out whether there are user games at the specified date.
    /// Corresponds to C: query_user_games_in_week_round.
    /// </summary>
    /// <param name="weekNumber">The week number.</param>
    /// <param name="weekRoundNumber">The week round number.</param>
    /// <returns>Whether there are user games.</returns>
    public static bool QueryUserGamesInWeekRound(int weekNumber, int weekRoundNumber)
    {
        foreach (User user in Variables.Users)
        {
            if (QueryUserGameInWeekRound(Variables.CurUser, weekNumber, weekRoundNumber))
                return true;
        }

        return false;
    }

    /// <summary>
    /// Get the user managing the team.
    /// Corresponds to C: user_from_team.
    /// </summary>
    /// <param name="tm">The team.</param>
    /// <returns>The user or null.</returns>
    public static User FromTeam(Team tm)
    {
        foreach (User user in Variables.Users)
        {
            if (user.Team == tm)
                return user;
        }

        return null;
    }

    /// <summary>
    /// Check the success counter of the user and offer a new job or fire him if the counter says so.
    /// Corresponds to C: user_job_offer.
    /// </summary>
    /// <param name="user">The user.</param>
    public static void JobOffer(User user)
    {
        Team newTeam = null;

        if ((float)MathHelper.Rnd(0, 1) > Variables.Constants.GetFloat("float_user_success_counter_check") ||
            Math.Abs(user.Counters[(int)CounterType.Success]) < (float)Variables.Constants.GetInt("int_user_success_offer_limit") * 0.9f)
            return;

        if (user.Counters[(int)CounterType.Success] < -(float)Variables.Constants.GetInt("int_user_success_offer_limit") * 0.9 &&
            user.Counters[(int)CounterType.Warning] == 0)
        {
            User.EventAdd(user, (int)EventType.Warning, -1, -1, null, $"The owners of {user.Team.Name} are not satisfied with the recent performance of the team. There are rumours they're looking for a new manager.");
            user.Counters[(int)CounterType.Warning] = 1;
            return;
        }

        if ((float)MathHelper.Rnd(0, 1) < Variables.Constants.GetFloat("float_user_success_base_prob") * Math.Log((float)Math.Abs(user.Counters[(int)CounterType.Success]) * Variables.Constants.GetFloat("float_user_success_prob_factor")))
        {
            if (user.Counters[(int)CounterType.Success] < 0)
            {
                newTeam = Team.GetNew(user.Team, true);
                User.EventAdd(user, (int)EventType.FireFailure, -1, -1, newTeam, null);
            }
            else if (user.Options.GetInt("int_opt_user_show_job_offers") != 0)
            {
                newTeam = Team.GetNew(user.Team, false);
                User.EventAdd(user, (int)EventType.JobOffer, -1, -1, newTeam, null);
            }
        }
    }

    /// <summary>
    /// Update the counters of the users.
    /// Corresponds to C: user_weekly_update_counters.
    /// </summary>
    /// <param name="user">The user.</param>
    public static void WeeklyUpdateCounters(User user)
    {
        int rank = Team.GetLeagueRank(user.Team, -1);
        int teamsLen = League.LeagueCupGetTeams(user.Team.Clid).Count;
        int[] rankBounds =
        {
            (int)Math.Round((double)Variables.Constants.GetFloat("float_user_success_table_bound_upper") * teamsLen),
            (int)Math.Round((double)Variables.Constants.GetFloat("float_user_success_table_bound_lower") * teamsLen)
        };
        int[] cnts = user.Counters;
        int increaseCapacity;
        float increaseSafety;

        cnts[(int)CounterType.TrainingCampThisWeek] = 0;

        if (cnts[(int)CounterType.StadiumCapacity] > 0)
        {
            increaseCapacity = MathHelper.Rndi(Variables.Constants.GetInt("int_stadium_improvement_base_seats") -
                Variables.Constants.GetInt("int_stadium_improvement_seats_variance"),
                Variables.Constants.GetInt("int_stadium_improvement_base_seats") +
                Variables.Constants.GetInt("int_stadium_improvement_seats_variance"));
            user.Team.Stadium.Capacity += Math.Min(cnts[(int)CounterType.StadiumCapacity], increaseCapacity);
            cnts[(int)CounterType.StadiumCapacity] =
                Math.Max(cnts[(int)CounterType.StadiumCapacity] - increaseCapacity, 0);
        }

        if (cnts[(int)CounterType.StadiumSafety] > 0)
        {
            increaseSafety = (float)MathHelper.Rnd(Variables.Constants.GetFloat("float_stadium_improvement_base_safety") -
                Variables.Constants.GetFloat("float_stadium_improvement_safety_variance"),
                Variables.Constants.GetFloat("float_stadium_improvement_base_safety") +
                Variables.Constants.GetFloat("float_stadium_improvement_safety_variance"));
            user.Team.Stadium.Safety += Math.Min((float)cnts[(int)CounterType.StadiumSafety] / 100, increaseSafety);
            user.Team.Stadium.Safety = Math.Min(user.Team.Stadium.Safety, 1);

            cnts[(int)CounterType.StadiumSafety] =
                Math.Max(cnts[(int)CounterType.StadiumSafety] - (int)Math.Round((double)increaseSafety * 100), 0);
        }

        if (League.QueryLeagueMatchesInWeek(League.LeagueFromClid(user.Team.Clid), Variables.Week))
        {
            if (rank < rankBounds[0])
                user.Counters[(int)CounterType.Success] += (rankBounds[0] - rank);
            else if (rank > rankBounds[1])
                user.Counters[(int)CounterType.Success] -= (rank - rankBounds[1]);
            else
            {
                if (user.Counters[(int)CounterType.Success] > 0)
                    user.Counters[(int)CounterType.Success] -= Variables.Constants.GetInt("int_user_success_mediocre_rank_change");
                else
                    user.Counters[(int)CounterType.Success] += Variables.Constants.GetInt("int_user_success_mediocre_rank_change");
            }
        }
    }

    /// <summary>
    /// Return a default new user event.
    /// Corresponds to C: user_event_new.
    /// </summary>
    /// <returns>A new user event.</returns>
    public static Event EventNew()
    {
        Event newEvent = new Event();
        newEvent.User = null;
        newEvent.Type = EventType.Warning;
        newEvent.Value1 = -1;
        newEvent.Value2 = -1;
        newEvent.ValuePointer = null;
        newEvent.ValueString = null;

        return newEvent;
    }

    /// <summary>
    /// Add an event with the specified values to the event array of the user.
    /// Corresponds to C: user_event_add.
    /// </summary>
    /// <param name="user">The user.</param>
    /// <param name="type">The event type.</param>
    /// <param name="value1">The value1.</param>
    /// <param name="value2">The value2.</param>
    /// <param name="valuePointer">The value pointer.</param>
    /// <param name="format">The format.</param>
    public static void EventAdd(User user, int type, int value1, int value2, object valuePointer, string format, params object[] args)
    {
        Event newEvent = EventNew();
        newEvent.User = user;
        newEvent.Type = (EventType)type;
        newEvent.Value1 = value1;
        newEvent.Value2 = value2;
        newEvent.ValuePointer = valuePointer;

        if (format != null)
            newEvent.ValueString = string.Format(format, args);
        else
            newEvent.ValueString = null;

        user.Events.Add(newEvent);
    }

    /// <summary>
    /// Remove an event from the user event array.
    /// Corresponds to C: user_event_remove.
    /// </summary>
    /// <param name="user">The user.</param>
    /// <param name="idx">The index of the event in the array.</param>
    public static void EventRemove(User user, int idx)
    {
        user.Events.RemoveAt(idx);
    }

    /// <summary>
    /// Show the next event for the current user.
    /// Corresponds to C: user_event_show_next.
    /// </summary>
    public static void EventShowNext()
    {
        User user = Variables.Users[Variables.CurUser];

        if (user.Events.Count == 0)
            return;

        Bygfoot.Stat4 = (int)Status0Value.StatusShowEvent;

        Event @event = user.Events[0];

        switch (@event.Type)
        {
            default:
                Debug.DebugPrintMessage($"user_event_show_next: unknown event type {(int)@event.Type}\n");
                break;
            case EventType.PlayerLeft:
                // game_gui_show_warning(_("%s has left your team because his contract expired."),
                //     @event.ValueString);
                break;
            case EventType.Warning:
                // game_gui_show_warning(@event.ValueString, null);
                break;
            case EventType.FireFinance:
                // game_gui_show_job_offer((Team)@event.ValuePointer, null,
                //     STATUS_JOB_OFFER_FIRE_FINANCE);
                break;
            case EventType.FireFailure:
                // game_gui_show_job_offer((Team)@event.ValuePointer, null,
                //     STATUS_JOB_OFFER_FIRE_FAILURE);
                break;
            case EventType.JobOffer:
                // game_gui_show_job_offer((Team)@event.ValuePointer, null,
                //     STATUS_JOB_OFFER_SUCCESS);
                break;
            case EventType.Overdraw:
                // game_gui_show_warning(...); // depends on int_finance_overdraw_positive
                break;
            case EventType.TransferOfferUser:
                // game_gui_show_warning(..., @event.ValueString);
                break;
            case EventType.TransferOfferCpu:
                // game_gui_show_warning(..., @event.ValueString);
                break;
            case EventType.TransferOfferRejectedBetterOffer:
            case EventType.TransferOfferRejectedFeeWage:
            case EventType.TransferOfferRejectedWage:
            case EventType.TransferOfferRejectedFee:
            case EventType.TransferOfferRejectedStars:
                // misc_print_grouped_int + game_gui_show_warning(...) -- not yet converted
                break;
            case EventType.TransferOfferMoney:
            case EventType.TransferOfferRoster:
                // game_gui_show_warning(...) -- not yet converted
                break;
            case EventType.PlayerCareerStop:
                // player_replace_by_new / player_remove_from_team + treeview_show_user_player_list()
                break;
            case EventType.Charity:
                // game_gui_show_warning(...)
                break;
        }

        EventRemove(user, 0);
    }

    /// <summary>
    /// Find out whether there are user events.
    /// Corresponds to C: query_user_events.
    /// </summary>
    /// <returns>Whether there are events.</returns>
    public static bool QueryUserEvents()
    {
        foreach (User user in Variables.Users)
        {
            if (user.Events.Count != 0)
                return true;
        }

        return false;
    }

    /// <summary>
    /// Change the team of a user.
    /// Corresponds to C: user_change_team.
    /// </summary>
    /// <param name="user">The user.</param>
    /// <param name="tm">The team.</param>
    public static void ChangeTeam(User user, Team tm)
    {
        int success = user.Counters[(int)CounterType.Success];

        // Reset the ticketprice of the old team to the default value
        user.Team.Stadium.TicketPrice = OptionHelper.ConstInt("int_team_stadium_ticket_price");

        user.Team = tm;
        user.TeamId = tm.Id;

        // user_set_up_team(user, false); -- not yet converted

        user.Counters[(int)CounterType.NewSponsor] = 0;
        user.Counters[(int)CounterType.Success] = (success < 0)
            ? 0
            : (int)Math.Round((double)success / 2);

        user.Sponsor = GetSponsor(user);

        for (int i = user.Events.Count - 1; i >= 0; i--)
            EventRemove(user, i);
    }

    /// <summary>
    /// Add an element to the user history filled with the given values.
    /// Corresponds to C: user_history_add.
    /// </summary>
    /// <param name="user">The user.</param>
    /// <param name="type">The history type.</param>
    /// <param name="teamName">The team name.</param>
    /// <param name="string0">The string0.</param>
    /// <param name="string1">The string1.</param>
    /// <param name="string2">The string2.</param>
    public static void HistoryAdd(User user, int type, string teamName, string string0, string string1, string string2)
    {
        int i;
        UserHistory his = new UserHistory();
        bool replace = false;
        int historyType = (int)type;

        his.TeamName = his.ContextStrings[0] =
            his.ContextStrings[1] = his.ContextStrings[2] = null;

        if (historyType == (int)UserHistoryType.WinFinal ||
            historyType == (int)UserHistoryType.LoseFinal ||
            historyType == (int)UserHistoryType.ReachCupRound)
        {
            for (i = 0; i < user.History.Count; i++)
            {
                int hisType = (int)user.History[i].Type;
                if ((hisType == (int)UserHistoryType.WinFinal ||
                    hisType == (int)UserHistoryType.LoseFinal ||
                    hisType == (int)UserHistoryType.ReachCupRound) &&
                    user.History[i].Season == Variables.Season &&
                    string.Equals(user.History[i].TeamName, teamName) &&
                    string.Equals(user.History[i].ContextStrings[0], string0))
                {
                    if (historyType == (int)UserHistoryType.ReachCupRound && string2 != null &&
                        string.Equals(user.History[i].ContextStrings[2], string2))
                        return;

                    his = user.History[i];
                    replace = true;
                    break;
                }
            }
        }

        if (historyType == (int)UserHistoryType.Promoted)
            user.Counters[(int)CounterType.Success] += Variables.Constants.GetInt("int_user_success_promotion");
        else if (historyType == (int)UserHistoryType.Relegated)
            user.Counters[(int)CounterType.Success] -= Variables.Constants.GetInt("int_user_success_relegation");

        his.Season = Variables.Season;
        his.Week = Variables.Week;
        his.Type = (UserHistoryType)historyType;

        if (replace)
        {
            if (string0 != null)
                Misc.MiscStringAssign(ref his.ContextStrings[0], string0);
            if (string1 != null)
                Misc.MiscStringAssign(ref his.ContextStrings[1], string1);
            if (string2 != null)
                Misc.MiscStringAssign(ref his.ContextStrings[2], string2);
            user.History.Sort(HistoryCompare);
        }
        else
        {
            his.TeamName = teamName;

            if (string0 != null)
                his.ContextStrings[0] = string0;
            if (string1 != null)
                his.ContextStrings[1] = string1;
            if (string2 != null)
                his.ContextStrings[2] = string2;

            user.History.Insert(0, his);
        }
    }

    /// <summary>
    /// Write the text corresponding to the history event into the buffer.
    /// Corresponds to C: user_history_to_string.
    /// </summary>
    /// <param name="history">The history.</param>
    /// <param name="buf">The buffer.</param>
    public static void HistoryToString(UserHistory history, ref string buf)
    {
        switch (history.Type)
        {
            case UserHistoryType.StartGame:
                buf = $"You start the game with {history.TeamName} in the {history.ContextStrings[0]}.";
                break;
            case UserHistoryType.FireFinance:
                buf = $"{history.TeamName} fires you because of financial mismanagement.\nYou find a new job with {history.ContextStrings[0]} in the {history.ContextStrings[1]}.";
                break;
            case UserHistoryType.FireFailure:
                buf = $"{history.TeamName} fires you because of unsuccessfulness.\nYou find a new job with {history.ContextStrings[0]} in the {history.ContextStrings[1]}.";
                break;
            case UserHistoryType.JobOfferAccepted:
                buf = $"{history.ContextStrings[0]} offer you a job in the {history.ContextStrings[1]}.\nYou accept the challenge and leave {history.TeamName}.";
                break;
            case UserHistoryType.EndSeason:
                buf = $"You finish the season in the {history.ContextStrings[0]} on rank {history.ContextStrings[1]}.";
                break;
            case UserHistoryType.Promoted:
                buf = $"You get promoted to the {history.ContextStrings[0]}.";
                break;
            case UserHistoryType.Relegated:
                buf = $"You get relegated to the {history.ContextStrings[0]}.";
                break;
            case UserHistoryType.WinFinal:
                buf = $"You win the {history.ContextStrings[0]} final against {history.ContextStrings[1]}.";
                break;
            case UserHistoryType.LoseFinal:
                buf = $"You lose in the {history.ContextStrings[0]} final against {history.ContextStrings[1]}.";
                break;
            case UserHistoryType.ReachCupRound:
                buf = $"You reach the {history.ContextStrings[1]} (round {history.ContextStrings[2]}) of the {history.ContextStrings[0]}.";
                break;
            case UserHistoryType.Champion:
                buf = $"You are champion of the {history.ContextStrings[0]}!";
                break;
            default:
                Debug.DebugPrintMessage($"user_history_to_string: unknown history type {(int)history.Type}.\n");
                goto case UserHistoryType.StartGame;
        }
    }

    /// <summary>
    /// Compare function for history sorting.
    /// Corresponds to C: user_history_compare.
    /// </summary>
    /// <param name="a">The first history.</param>
    /// <param name="b">The second history.</param>
    /// <returns>The comparison result.</returns>
    public static int HistoryCompare(object a, object b)
    {
        int returnValue = 0;
        UserHistory his1 = (UserHistory)a;
        UserHistory his2 = (UserHistory)b;

        if (his1.Season < his2.Season)
            returnValue = 1;
        else if (his1.Season > his2.Season)
            returnValue = -1;
        else if (his1.Week < his2.Week)
            returnValue = 1;
        else if (his1.Week > his2.Week)
            returnValue = -1;

        return returnValue;
    }

    /// <summary>
    /// Increase the user success counter when the user is successful in a cup.
    /// Corresponds to C: user_add_cup_success.
    /// </summary>
    /// <param name="user">The user.</param>
    /// <param name="cup">The cup.</param>
    /// <param name="round">The round.</param>
    /// <param name="type">The history type.</param>
    public static void AddCupSuccess(User user, Cup cup, int round, int type)
    {
        int historyType = (int)type;
        bool international = League.QueryLeagueCupHasProperty(cup.Id, "international");
        bool national = League.QueryLeagueCupHasProperty(cup.Id, "national");

        if (historyType == (int)UserHistoryType.WinFinal)
        {
            if (international)
                user.Counters[(int)CounterType.Success] += Variables.Constants.GetInt("int_user_success_international_winner");
            else if (national)
                user.Counters[(int)CounterType.Success] += Variables.Constants.GetInt("int_user_success_national_winner");
        }
        else if (historyType == (int)UserHistoryType.LoseFinal)
        {
            if (international)
                user.Counters[(int)CounterType.Success] += Variables.Constants.GetInt("int_user_success_international_final");
            else if (national)
                user.Counters[(int)CounterType.Success] += Variables.Constants.GetInt("int_user_success_national_final");
        }
        else if (historyType == (int)UserHistoryType.ReachCupRound)
        {
            if (round == Cup.CupFromClid(cup.Id).Rounds.Count - 2)
            {
                if (international)
                    user.Counters[(int)CounterType.Success] += Variables.Constants.GetInt("int_user_success_international_semis");
                else if (national)
                    user.Counters[(int)CounterType.Success] += Variables.Constants.GetInt("int_user_success_national_semis");
            }
            else if (round == Cup.CupFromClid(cup.Id).Rounds.Count - 3)
            {
                if (international)
                    user.Counters[(int)CounterType.Success] += Variables.Constants.GetInt("int_user_success_international_quarter");
                else if (national)
                    user.Counters[(int)CounterType.Success] += Variables.Constants.GetInt("int_user_success_national_quarter");
            }
        }
    }

    /// <summary>
    /// Find out whether there's a user who didn't have his turn before a new week round begins.
    /// Corresponds to C: query_user_no_turn.
    /// </summary>
    /// <returns>Whether there is no turn.</returns>
    public static bool QueryUserNoTurn()
    {
        foreach (User user in Variables.Users)
        {
            if (user.Counters[(int)CounterType.TookTurn] == 0)
                return true;
        }

        return false;
    }

    /// <summary>
    /// Get a random sponsor for the user.
    /// Corresponds to C: user_get_sponsor.
    /// </summary>
    /// <param name="user">The user.</param>
    /// <returns>The sponsor.</returns>
    public static UserSponsor GetSponsor(User user)
    {
        UserSponsor newSponsor = new UserSponsor();
        int sucFactor = (Variables.Users[Variables.CurUser].Counters[(int)CounterType.Success] < 0) ? -1 : 1;
        string[] names =
        {
            " Systems", " Communications", " Holdings", " Industries", " Company",
            " Telecommunications", " Labs", " Technologies", " Chemicals", " Energy",
            " Bank", " Products", " Software", " Scientific", " Financial",
            " Petroleum", " Restaurants", " Data Systems"
        };
        string[] shortNames =
        {
            " Ltd.", " Assoc.", " Co.", " Ent.", " &amp; Co.", " Corp.", " Group"
        };
        string[] nameAdd =
        {
            " &amp; Sons", " &amp; Daughters", " Bros."
        };

        newSponsor.Name = NameList.GetRandomLastName(NameList.GetListFromSid(user.Team.NamesFile));
        if ((float)MathHelper.Rnd(0, 1) < 0.2)
            newSponsor.Name += nameAdd[MathHelper.Rndi(0, 2)];
        newSponsor.Name += names[MathHelper.Rndi(0, 17)];
        if ((float)MathHelper.Rnd(0, 1) < 0.7)
            newSponsor.Name += shortNames[MathHelper.Rndi(0, 6)];

        newSponsor.Contract = 4 * MathHelper.Rndi(9, 36);

        int benefit = (int)Math.Round((double)
            ((((OptionHelper.ConstFloat("float_sponsor_wage_percentage_upper") -
                OptionHelper.ConstFloat("float_sponsor_wage_percentage_lower")) /
                (2 * (float)OptionHelper.ConstInt("int_user_success_offer_limit"))) *
                (float)Variables.Users[Variables.CurUser].Counters[(int)CounterType.Success]
                + ((OptionHelper.ConstFloat("float_sponsor_wage_percentage_upper") -
                    OptionHelper.ConstFloat("float_sponsor_wage_percentage_lower")) / 2)) *
                (1 + sucFactor * ((float)newSponsor.Contract / 52 - 1) *
                OptionHelper.ConstFloat("float_sponsor_contract_length_factor")) *
                (Finance.WageUnit(Variables.Users[Variables.CurUser].Team) *
                Variables.Users[Variables.CurUser].Team.Players.Count)));
        benefit = MathHelper.RoundInteger(benefit, 2);
        newSponsor.Benefit = benefit;

        return newSponsor;
    }

    /// <summary>
    /// Show a list of sponsors for the user to choose from.
    /// Corresponds to C: user_show_sponsors.
    /// </summary>
    public static void ShowSponsors()
    {
        int numOffers;
        List<UserSponsor> sponsors = new List<UserSponsor>();
        UserSponsor sponsor;

        if (Math.Abs(Variables.Users[Variables.CurUser].Counters[(int)CounterType.Success]) >=
            OptionHelper.ConstInt("int_user_success_offer_limit"))
            numOffers = (Variables.Users[Variables.CurUser].Counters[(int)CounterType.Success] < 0)
                ? OptionHelper.ConstInt("int_sponsor_offers_lower")
                : OptionHelper.ConstInt("int_sponsor_offers_upper");
        else
            numOffers = (int)Math.Round((double)((OptionHelper.ConstInt("int_sponsor_offers_upper") -
                OptionHelper.ConstInt("int_sponsor_offers_lower")) /
                (2 * (float)OptionHelper.ConstInt("int_user_success_offer_limit"))) *
                Variables.Users[Variables.CurUser].Counters[(int)CounterType.Success]
                + ((OptionHelper.ConstInt("int_sponsor_offers_upper") -
                    OptionHelper.ConstInt("int_sponsor_offers_lower")) / 2) + 1);

        numOffers += MathHelper.Rndi(-1, 1);
        if (numOffers <= 0)
            numOffers = 1;

        for (int i = 0; i < numOffers; i++)
        {
            sponsor = GetSponsor(Variables.Users[Variables.CurUser]);
            sponsors.Add(sponsor);
        }

        // window_create(WINDOW_SPONSORS);
        // treeview_show_sponsors(sponsors);
    }

    /// <summary>
    /// The current sponsor offers to continue.
    /// Corresponds to C: user_show_sponsor_continue.
    /// </summary>
    public static void ShowSponsorContinue()
    {
        User user = Variables.Users[Variables.CurUser];
        UserSponsor sponsor = User.GetSponsor(user);

        List<UserSponsor> sponsors = new List<UserSponsor>();
        sponsors.Add(sponsor);

        // window_create(WINDOW_SPONSORS);
        // treeview_show_sponsors(sponsors);

        // sprintf(buf, ...);

        // game_gui_show_warning(...);

        User.EventRemove(user, 0);
    }

    /// <summary>
    /// Load a MM file.
    /// Corresponds to C: user_mm_load_file.
    /// </summary>
    /// <param name="filename">The filename.</param>
    /// <param name="mmatches">The matches.</param>
    public static void MMLoadFile(string filename, List<MemMatch> mmatches)
    {
        User user = Variables.Users[Variables.CurUser];

        string prefix = filename.Substring(0, filename.Length - 8);
        string matchesFile = prefix + "___mmatches";

        FileHelper.Decompress(filename);

        if (mmatches == null)
        {
            Free.FreeMmatches(user.Mmatches, true);
            user.Mmatches = new List<MemMatch>();
            mmatches = user.Mmatches;
        }

        MmatchesXml.MmatchesRead(matchesFile, mmatches);

        string dirname = Directory.GetCurrentDirectory();
        List<string> files = FileHelper.GetDirectoryContents(dirname, prefix, "");

        // Remove the zipfile from the list.
        for (int i = files.Count - 1; i >= 0; i--)
        {
            if (Path.GetFileName(files[i]) == Path.GetFileName(filename))
                files.RemoveAt(i);
        }

        FileHelper.RemoveFiles(files);

        if (mmatches == null)
            user.MmatchesFile = filename;

        user.Mmatches = mmatches;
    }

    /// <summary>
    /// Add the last match to the MM file.
    /// Corresponds to C: user_mm_add_last_match.
    /// </summary>
    /// <param name="loadFile">Whether to load the matches from the file first.</param>
    /// <param name="saveFile">Whether to save the MM array to file afterwards.</param>
    public static void MMAddLastMatch(bool loadFile, bool saveFile)
    {
        User user = Variables.Users[Variables.CurUser];
        MemMatch newMatch = new MemMatch();
        Fixture fix = user.LiveGame.Fix;
        string buf = null;

        if (fix.Clid < Bygfoot.IdCupStart)
            newMatch.CompetitionName = League.LeagueCupGetNameString(fix.Clid);
        else
        {
            Fixture.GetCupRoundName(fix, ref buf);
            newMatch.CompetitionName =
                string.Format("{0} {1}", League.LeagueCupGetNameString(fix.Clid), buf);
        }

        newMatch.CountryName = Variables.Country.Name;
        newMatch.Neutral = !fix.HomeAdvantage;
        newMatch.UserTeam = fix.TeamIds[0] != user.TeamId ? 1 : 0;
        newMatch.LiveGame = user.LiveGame;

        // This tells the free function NOT to free the user live game.
        user.LiveGame.StartedGame = -1;
        user.LiveGame.Units = new List<LiveGameUnit>();

        if (loadFile)
            MMLoadFile(user.MmatchesFile, null);

        user.Mmatches.Add(newMatch);

        // game_gui_print_message(_("Memorable match added.")); -- not yet converted

        if (saveFile)
            MMSaveFile(user.MmatchesFile, user.Mmatches);
    }

    /// <summary>
    /// Save an MM file.
    /// Corresponds to C: user_mm_save_file.
    /// </summary>
    /// <param name="filename">The filename.</param>
    /// <param name="mmatches">The matches.</param>
    public static void MMSaveFile(string filename, List<MemMatch> mmatches)
    {
        // Strip the ".bmm.zip" suffix (last 8 chars) and append "___".
        string prefix = filename.Substring(0, filename.Length - 8) + "___";

        MmatchesXml.MmatchesWrite(prefix, mmatches);

        FileHelper.CompressFiles(filename, prefix);
    }

    /// <summary>
    /// Set an appropriate filename for the memorable matches file.
    /// Corresponds to C: user_mm_set_filename.
    /// </summary>
    /// <param name="filename">The filename.</param>
    /// <param name="dest">The destination.</param>
    public static void MMSetFilename(string filename, ref string dest)
    {
        User user = Variables.Users[Variables.CurUser];

        if (filename.EndsWith(".bmm.zip"))
        {
            if (dest == null)
                user.MmatchesFile = filename;
            else
                dest = filename;
            return;
        }

        string buf = filename;

        while (buf.EndsWith(".bmm") || buf.EndsWith(".zip"))
            buf = buf.Substring(0, buf.Length - 4);

        if (dest == null)
            user.MmatchesFile = buf + ".bmm.zip";
        else
            dest = $"{buf}.bmm.zip";
    }

    /// <summary>
    /// Import an MM file into the user's MMs.
    /// Corresponds to C: user_mm_import_file.
    /// </summary>
    /// <param name="filename">The filename.</param>
    public static void MMImportFile(string filename)
    {
        List<MemMatch> mmArray = new List<MemMatch>();
        User user = Variables.Users[Variables.CurUser];

        MMLoadFile(filename, mmArray);

        foreach (MemMatch mm in mmArray)
            user.Mmatches.Add(mm);
    }

    /// <summary>
    /// Export a match to a file.
    /// Corresponds to C: user_mm_export_file.
    /// </summary>
    /// <param name="filename">The filename.</param>
    public static void MMExportFile(string filename)
    {
        string dest = null;
        List<MemMatch> mmatches = new List<MemMatch>();

        MMSetFilename(filename, ref dest);

        mmatches.Add(Variables.Users[Variables.CurUser].Mmatches[Bygfoot.Stat4]);

        MMSaveFile(dest, mmatches);
    }

    /// <summary>
    /// This will store the default team of a user.
    /// Corresponds to C: store_default_team.
    /// </summary>
    /// <param name="user">The user.</param>
    public static void StoreDefaultTeam(User user)
    {
        user.DefaultTeam = new List<int>();

        foreach (Player player in user.Team.Players)
        {
            user.DefaultTeam.Add(player.Id);
        }

        user.DefaultStructure = user.Team.Structure;
        user.DefaultStyle = user.Team.Style;
        user.DefaultBoost = user.Team.Boost;
    }

    /// <summary>
    /// This will restore the default team.
    /// Corresponds to C: restore_default_team.
    /// </summary>
    /// <param name="user">The user.</param>
    public static void RestoreDefaultTeam(User user)
    {
        for (int i = 0; i < user.Team.Players.Count; i++)
        {
            int player1 = user.DefaultTeam[i];
            int player2 = user.Team.Players[i].Id;

            if (player1 != player2)
            {
                // We don't want to stop because a player has been removed from your team.
                int player1Index = Player.IdIndex(user.Team, player1, false);
                int player2Index = Player.IdIndex(user.Team, player2, false);

                if (player1Index == -1 || player2Index == -1)
                    return;

                Player.Swap(user.Team, player1Index, user.Team, player2Index);
            }
        }

        Team.ChangeStructure(user.Team, user.DefaultStructure);
        Team.ChangeAttributeWithMessage(user.Team, (int)TeamAttribute.Style, user.DefaultStyle);
        Team.ChangeAttributeWithMessage(user.Team, (int)TeamAttribute.Boost, user.DefaultBoost);

        // game_gui_write_meters(current_user.tm); -- not yet converted
        // game_gui_write_radio_items(); -- not yet converted
    }
}

/// <summary>
/// Types of events for a user. Corresponds to C enum EventType.
/// </summary>
public enum EventType
{
    Warning = 0,                  // EVENT_TYPE_WARNING
    PlayerLeft,                   // EVENT_TYPE_PLAYER_LEFT
    Payback,                      // EVENT_TYPE_PAYBACK
    Overdraw,                     // EVENT_TYPE_OVERDRAW
    JobOffer,                     // EVENT_TYPE_JOB_OFFER
    FireFinance,                  // EVENT_TYPE_FIRE_FINANCE
    FireFailure,                  // EVENT_TYPE_FIRE_FAILURE
    TransferOfferUser,            // EVENT_TYPE_TRANSFER_OFFER_USER
    TransferOfferCpu,             // EVENT_TYPE_TRANSFER_OFFER_CPU
    TransferOfferRejectedBetterOffer, // EVENT_TYPE_TRANSFER_OFFER_REJECTED_BETTER_OFFER
    TransferOfferRejectedFeeWage, // EVENT_TYPE_TRANSFER_OFFER_REJECTED_FEE_WAGE
    TransferOfferRejectedWage,    // EVENT_TYPE_TRANSFER_OFFER_REJECTED_WAGE
    TransferOfferRejectedFee,     // EVENT_TYPE_TRANSFER_OFFER_REJECTED_FEE
    TransferOfferRejectedStars,   // EVENT_TYPE_TRANSFER_OFFER_REJECTED_STARS
    TransferOfferMoney,           // EVENT_TYPE_TRANSFER_OFFER_MONEY
    TransferOfferRoster,          // EVENT_TYPE_TRANSFER_OFFER_ROSTER
    PlayerCareerStop,             // EVENT_TYPE_PLAYER_CAREER_STOP
    Charity,                      // EVENT_TYPE_CHARITY
    End                           // EVENT_TYPE_END
}

/// <summary>
/// A structure representing an event for a user. This is used to show information like a successful transfer or a job offer. 
/// Corresponds to C struct Event.
/// </summary>
public class Event
{
    /// <summary>Pointer to the user the event belongs to. Corresponds to C: User *user.</summary>
    public User User { get; set; }

    /// <summary>Type of the event. See #EventType. Corresponds to C: gint type.</summary>
    public EventType Type { get; set; }

    /// <summary>Some values that are used for different purposes. Corresponds to C: gint value1, value2.</summary>
    public int Value1 { get; set; }
    public int Value2 { get; set; }

    /// <summary>A pointer for different purposes. Corresponds to C: gpointer value_pointer.</summary>
    public object ValuePointer { get; set; }

    /// <summary>A string for different purposes. Corresponds to C: gchar *value_string.</summary>
    public string ValueString { get; set; }
}
