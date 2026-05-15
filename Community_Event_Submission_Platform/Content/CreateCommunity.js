//function createCommunity() {
//    const payload = {
//        name: document.getElementById("communityName").value.trim(),
//        description: document.getElementById("communityDesc").value.trim(),
//        privacy: document.getElementById("communityPrivacy").value ?? "public"
//    };

//    fetch("/Events/CreateCommunity", {
//        method: "POST",
//        headers: { "Content-Type": "application/json" },
//        body: JSON.stringify(payload)
//    })
//        .then(res => res.json())
//        .then(data => {
//            if (data.success) {
//                alert("Community created! Invite Code: " + data.invite_code);
//                window.location.href = "/Admin/Dashboard"; // 👈 redirect
//            } else {
//                alert("Error: " + data.message);
//            }
//        })
//        .catch(err => console.error("Request failed:", err));
//}

// //Mark attended — unlocks event visibility
//function markAttended(communityId) {
//    if (!confirm("Mark yourself as attended? This will unlock community events."))
//        return;

//    $.ajax({
//        url: "/Community/MarkAttended",
//        type: "POST",
//        data: { community_id: communityId },
//        success: function (response) {
//            if (response.success) {
//                alert(response.message);
//                getCommunityEvents(communityId); // load events
//            } else {
//                alert(response.message);
//            }
//        }
//    });
//}

//// Get events — only visible after attending
//function getCommunityEvents(communityId) {
//    $.ajax({
//        url: "/Community/GetCommunityEvents",
//        type: "GET",
//        data: { community_id: communityId },
//        success: function (response) {
//            if (response.success) {
//                let html = '';
//                $.each(response.data, function (i, item) {
//                    html += `
//                        <div class="event-card">
//                            <div class="event-title">${item.title}</div>
//                            <div class="event-date">${item.event_date}</div>
//                            <div class="event-location">${item.location}</div>
//                        </div>`;
//                });
//                $('#eventList').html(html);
//            } else {
//                $('#eventList').html(`
//                    <div class="alert alert-warning">
//                        <i class="fa fa-lock"></i>
//                        ${response.message}
//                    </div>`);
//            }
//        }
//    });
//}