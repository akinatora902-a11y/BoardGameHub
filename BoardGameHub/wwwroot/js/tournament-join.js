document.addEventListener("click", async (event) => {
    const button = event.target.closest(".btn-join-tournament");
    if (!button) return;

    button.disabled = true;

    const token = document.querySelector('meta[name="csrf-token"]').content;
    const response = await fetch(`/api/TournamentRegistrationApi/${button.dataset.tournamentId}`, {
        method: "POST",
        headers: { "RequestVerificationToken": token }
    });

    if (response.redirected) {
        window.location.href = response.url;
        return;
    }

    if (response.ok) {
        button.textContent = "Joined";
        return;
    }

    button.disabled = false;
    const data = await response.json().catch(() => null);
    alert(data?.message ?? "Join failed.");
});