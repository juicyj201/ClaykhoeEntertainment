function fadeSection(){
    const fadeSection = document.querySelectorAll('.fade-section');
    //const fadeSection = document.getElementsByClassName('fade-section');

    const observerOptions = {
      threshold: 0.5 // Triggers when 10% of the section is visible
    };

    const observer = new IntersectionObserver((entries, observer) => {
      entries.forEach(entry => {
        if (entry.isIntersecting) {
          // Add the class to start the CSS transition
          entry.target.classList.add('is-visible');

          // Stop observing the element so it only happens once
          observer.unobserve(entry.target);
        }
      });
    }, observerOptions);

    if(fadeSection){
      console.log('Fade section isn\'t null');
      fadeSection.forEach (section => 
        {
            observer.observe(section);
        });
    }
  }

//playing video
function loadVids(){
  const videoEl = document.getElementById('video1');
  console.log('video tags already has controls: '+videoEl.hasAttribute('controls'));
  videoEl.setAttribute('controls', '');

  fetch('resources/vids/1.mp4')
    .then(response => response.blob())
    .then(videoBlob => {
      videoBlob
        playVideoFromBlob(videoBlob);
    });

    function playVideoFromBlob(videoBlob) {
      const objectUrl = URL.createObjectURL(videoBlob);
    
      // Important: Revoke any existing object URL to prevent memory leaks
      if (videoEl.currentSrc && videoEl.currentSrc.startsWith('blob:')) {
          URL.revokeObjectURL(videoEl.currentSrc);
      }
    
      videoEl.src = objectUrl;
      //videoEl.controls = true;
      videoEl.load(); // Loads the new source
      //videoEl.play(); // Optional: automatically start playback
    }
}

function playPause(id) {
  var vid = document.getElementById(id);
  if (vid.paused) {
    vid.play();
  } else {
    vid.pause();
  }
}