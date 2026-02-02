//NEW STUFF AS UPDATE FOR TAILWIND CSS
const dropZone = document.getElementById('dropZone');
const fileInput = document.getElementById('fileInput');
const fileName = document.getElementById('fileName');
const uploadForm = document.getElementById('uploadForm');
// dropZone.addEventListener('click', () => fileInput.click());
dropZone.addEventListener('dragover', (e) => {
  e.preventDefault();
  dropZone.classList.add('bg-base-200');
});
dropZone.addEventListener('dragleave', () => {
  dropZone.classList.remove('bg-base-200');
});
dropZone.addEventListener('drop', (e) => {
  e.preventDefault();
  dropZone.classList.remove('bg-base-200');
  const files = e.dataTransfer.files;
  if (files.length > 0) {
    fileInput.files = files;
    displayFileName(files[0]);
  }
});
fileInput.addEventListener('change', (e) => {
  if (e.target.files.length > 0) {
    displayFileName(e.target.files[0]);
  }
});
function displayFileName(file) {
  fileName.textContent = `Selected: ${file.name} (${(file.size / 1024 / 1024).toFixed(2)} MB)`;
  fileName.classList.remove('hidden');
}
uploadForm.addEventListener('submit', function(e) {
  e.preventDefault();
  const random = Math.random();
  if (random > 0.2) {
    document.getElementById('uploadSuccessModal').showModal();
    this.reset();
    fileName.classList.add('hidden');
  } else {
    document.getElementById('uploadErrorModal').showModal();
  }
});


//SHOW MODALS
function showModal(dialogElement) {
  if(dialogElement === 'SuccessModal' || dialogElement === 'ErrorModal' || dialogElement === 'UploadSuccessModal' || dialogElement === 'UploadErrorModal'){
    document.getElementById(dialogElement).showModal();
  }
}

function closeModal(dialogElement) {
  if(dialogElement === 'SuccessModal' || dialogElement === 'ErrorModal' || dialogElement === 'UploadSuccessModal' || dialogElement === 'UploadErrorModal'){
    document.getElementById(dialogElement).closeModal();
  }
}

function togglePassword(pass){
  var x = document.getElementById(pass);
  if (x.type === "password") {
    x.type = "text";
  } else {
    x.type = "password";
  }
}

// LOADING ANIMATION WITH NAME
document.addEventListener('DOMContentLoaded', function(e){
  const dropZone1 = document.getElementById('dropZone');
  const fileInput1 = document.getElementById('fileInput');
  dropZone1.addEventListener('click', () => fileInput1.click());

  var ownVideos = document.querySelectorAll('iframe');
    
  ownVideos.forEach(function(video) {
      try {
          // Check if we can access the iframe's content (same-origin policy applies)
          var iframeDoc = video.contentDocument || video.contentWindow.document;
          
          if (iframeDoc && iframeDoc.body) {
              var frameContent = iframeDoc.body.innerHTML;
              
              if (frameContent) {
                  iframeDoc.body.innerHTML = frameContent.replace(/autoplay/g, '');
              }
          }
      } catch (error) {
          // If we can't access the iframe content due to CORS/same-origin policy
          console.warn('Cannot access iframe content:', error.message);
      }
  }); 
});