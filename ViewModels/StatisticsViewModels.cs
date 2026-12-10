namespace clubmanager.ViewModels;

public class AdminStatisticsVm
{
    public int TotalClubs { get; set; }
    public int ActiveClubs { get; set; }
    public int PendingRequests { get; set; }
    public int ApprovedRequests { get; set; }
    public int RejectedRequests { get; set; }
    public int TotalEvents { get; set; }
    public bool EventsTableAvailable { get; set; } = true;
    public List<ClubStatisticsRowVm> Clubs { get; set; } = new();
}

public class ClubStatisticsRowVm
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int MemberCount { get; set; }
    public int Capacity { get; set; }
    public int PendingRequests { get; set; }
}

public class MemberStatisticsVm
{
    public int JoinedClubCount { get; set; }
    public int PendingRequests { get; set; }
    public int ApprovedRequests { get; set; }
    public int RejectedRequests { get; set; }
    public List<MemberClubRowVm> Clubs { get; set; } = new();
    public List<MemberJoinRequestRowVm> Requests { get; set; } = new();
}

public class MemberClubRowVm
{
    public int ClubId { get; set; }
    public string ClubName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime JoinedOn { get; set; }
}

public class MemberJoinRequestRowVm
{
    public string ClubName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string Status { get; set; } = string.Empty;
}
