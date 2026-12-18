export default {
  async scheduled(_controller, env, _ctx) {
    const baseUrl = (env.LINGO_APP_URL || '').replace(/\/+$/, '');
    if (!baseUrl || !env.CRON_SECRET) {
      console.error('Missing LINGO_APP_URL or CRON_SECRET');
      return;
    }

    const url = `${baseUrl}/api/jobs/send-reminders`;

    // Retry up to 3 times to absorb Render free-tier cold starts (~30s)
    for (let attempt = 1; attempt <= 3; attempt++) {
      try {
        const res = await fetch(url, {
          method: 'POST',
          headers: { 'X-Cron-Secret': env.CRON_SECRET },
        });
        if (res.ok) {
          console.log(`Reminders run OK (attempt ${attempt}):`, await res.text());
          return;
        }
        console.warn(`Attempt ${attempt} returned HTTP ${res.status}`);
      } catch (err) {
        console.warn(`Attempt ${attempt} error:`, err);
      }
      if (attempt < 3) {
        await new Promise((r) => setTimeout(r, 10_000));
      }
    }

    throw new Error('Failed to trigger Lingo reminders after 3 attempts');
  },
};
