async function getUserById() {
  const userId = document.getElementById("lookupId").value;
  if (!userId) return;

  try {
    const u = await sendRequest("/auth/user/" + userId, "GET");
    document.getElementById("userDetails").innerHTML = `
      <p><strong>User ID:</strong> ${u.userId}</p>
      <p><strong>Name:</strong> ${u.firstName} ${u.lastName}</p>
      <p><strong>Email:</strong> ${u.email}</p>
      <p><strong>Role:</strong> ${u.role}</p>
      <p><strong>Created At:</strong> ${u.createdAt}</p>
    `;
  } catch (err) {
    showAlert(err.message, true);
  }
}