// Plays the demo videos. This is a copy of shared/demo.js in o0lp/o0lp-site, so change it there first.
// The static files of some hosts don't answer requests for a part of a file, and Safari plays no video without that. So a
// video is fetched as a whole and played from memory. Nothing is fetched before a visitor plays it or it starts by itself.
const phone = matchMedia('(max-width: 620px)');
// Apple's browsers, also Chrome on an iPhone, get H.264. They have had trouble with WebM from memory.
const apple = navigator.vendor.startsWith('Apple');
const calm = matchMedia('(prefers-reduced-motion: reduce)').matches || navigator.connection?.saveData;

for (const demo of document.querySelectorAll('[data-demo]')) {
  const video = demo.querySelector('video');
  const cover = demo.querySelector('[data-play]');
  const chapters = [...demo.querySelectorAll('[data-at]')];
  const file = `/video/${demo.dataset.demo}${phone.matches ? '-phone' : ''}`;
  let loading;

  video.replaceChildren(); // The sources are for browsers without scripts.
  video.controls = false;
  video.poster = `${file}.webp`;
  cover.hidden = false;

  const load = () => loading ??= (async () => {
    const type = !apple && video.canPlayType('video/webm; codecs="av01.0.08M.08"') ? 'webm' : 'mp4';
    const answer = await fetch(`${file}.${type}`);
    if (!answer.ok) throw new Error(`The demo answered ${answer.status}.`);
    video.src = URL.createObjectURL(await answer.blob());
  })();

  const play = async (from) => {
    demo.dataset.state = 'loading';
    try {
      if (!video.src) {
        video.load(); // It has nothing to load yet, but this tells an iPhone that the visitor asked for the video.
        await load();
      }
      // Never wait for the video before this: Apple's browsers don't even read its length until it plays.
      const started = video.play();
      if (from !== undefined) {
        if (!video.readyState) await Promise.race([new Promise((resolve) => { video.addEventListener('loadedmetadata', resolve, { once: true }); }), started]);
        video.currentTime = from;
      }
      await started;
      if (!video.paused) demo.dataset.state = 'playing'; // A video that already played reports no new start.
      video.controls = true;
      cover.hidden = true;
    } catch (problem) {
      // Another click can stop a start that was still under way. That is not a failure.
      if (problem?.name === 'AbortError') return;
      cover.hidden = false;
      // The browser wants another tap, for example on an iPhone that saves power. The video is ready for it.
      if (problem?.name === 'NotAllowedError') {
        demo.dataset.state = 'paused';
        return;
      }
      loading = undefined;
      video.removeAttribute('src');
      demo.dataset.state = 'failed';
    }
  };

  cover.addEventListener('click', async () => {
    await play();
    if (cover.hidden) video.focus({ preventScroll: true });
  });
  for (const chapter of chapters) chapter.addEventListener('click', () => play(Number(chapter.dataset.at)));

  video.addEventListener('play', () => {
    demo.dataset.state = 'playing';
    // One video at a time.
    for (const other of document.querySelectorAll('[data-demo] video')) if (other !== video) other.pause();
  });
  video.addEventListener('pause', () => { demo.dataset.state = 'paused'; });
  video.addEventListener('ended', () => {
    demo.dataset.state = 'ended';
    cover.querySelector('span').textContent = 'Watch again';
    cover.hidden = false;
  });
  const follow = () => {
    const now = video.currentTime + 0.05;
    chapters.forEach((chapter, index) => {
      const start = Number(chapter.dataset.at);
      const end = Number(chapters[index + 1]?.dataset.at ?? video.duration);
      chapter.toggleAttribute('aria-current', now >= start && now < end || (video.ended && index === chapters.length - 1));
      chapter.style.setProperty('--done', Math.min(1, Math.max(0, (now - start) / (end - start))));
    });
  };
  video.addEventListener('timeupdate', follow);
  video.addEventListener('seeked', follow);

  // The first demo starts by itself, without sound and once. On a phone it would cost data that nobody asked for.
  if ('autoplay' in demo.dataset && !calm && !phone.matches) {
    const seen = new IntersectionObserver((entries) => {
      // A busy browser reports several changes at once. The last one is how it is now.
      if (!entries.at(-1).isIntersecting) return;
      seen.disconnect();
      if (!loading) play();
    }, { threshold: 0.4 });
    seen.observe(video);
  }
}
