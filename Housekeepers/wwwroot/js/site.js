document.addEventListener('DOMContentLoaded', function () {

    // Mobile menu toggle
    const mobileMenuToggle = document.getElementById('mobileMenuToggle');
    const navbar = document.getElementById('navbar');

    if (mobileMenuToggle) {
        mobileMenuToggle.addEventListener('click', function () {
            this.classList.toggle('active');
            navbar.classList.toggle('active');
        });

        // Close menu when clicking outside
        document.addEventListener('click', function (event) {
            const isClickInsideNav = navbar.contains(event.target);
            const isClickOnToggle = mobileMenuToggle.contains(event.target);

            if (!isClickInsideNav && !isClickOnToggle && navbar.classList.contains('active')) {
                navbar.classList.remove('active');
                mobileMenuToggle.classList.remove('active');
            }
        });

        // Close menu when clicking on a link
        const navLinks = navbar.querySelectorAll('a');
        navLinks.forEach(link => {
            link.addEventListener('click', function () {
                navbar.classList.remove('active');
                mobileMenuToggle.classList.remove('active');
            });
        });
    }

    // Navbar scroll effect
    const nav = document.querySelector('nav');

    window.addEventListener('scroll', function () {
        if (window.scrollY > 50) {
            nav.classList.add('scrolled');
        } else {
            nav.classList.remove('scrolled');
        }
    });

    const modal = document.getElementById('registerModal');
    const openModalBtn = document.getElementById('openRegisterModal');
    const openModalCTABtn = document.getElementById('openRegisterModalCTA');
    const closeModalBtn = document.getElementById('closeModal');

    // Check if modal should be shown on page load (after validation error)
    if (modal && modal.classList.contains('show')) {
        document.body.style.overflow = 'hidden';
    }

    // Open modal
    function openModal(e) {
        e.preventDefault();
        modal.classList.add('show');
        document.body.style.overflow = 'hidden';
    }

    // Close modal
    function closeModal() {
        modal.classList.remove('show');
        document.body.style.overflow = 'auto';
    }

    if (openModalBtn) {
        openModalBtn.addEventListener('click', openModal);
    }

    if (openModalCTABtn) {
        openModalCTABtn.addEventListener('click', openModal);
    }

    if (closeModalBtn) {
        closeModalBtn.addEventListener('click', closeModal);
    }

    // Close modal when clicking outside
    window.addEventListener('click', function (event) {
        if (event.target === modal) {
            closeModal();
        }
    });

    // Close modal on ESC key
    document.addEventListener('keydown', function (event) {
        if (event.key === 'Escape' && modal.classList.contains('show')) {
            closeModal();
        }
    });

    // Close alert messages
    const closeAlertBtns = document.querySelectorAll('.close-alert');
    closeAlertBtns.forEach(btn => {
        btn.addEventListener('click', function () {
            this.parentElement.style.display = 'none';
        });
    });

    // Auto-hide success messages after 5 seconds
    const successMessages = document.querySelectorAll('.alert-success');
    successMessages.forEach(msg => {
        setTimeout(() => {
            msg.style.display = 'none';
        }, 5000);
    });


    // Photo Upload with Preview and Drag & Drop
    const photoInput = document.getElementById('ProfilePhoto');
    const photoPreview = document.getElementById('photoPreview');
    const previewImage = document.getElementById('previewImage');
    const photoUploadArea = document.getElementById('photoUploadArea');
    const removePhotoBtn = document.getElementById('removePhoto');

    if (photoInput) {
        // File input change
        photoInput.addEventListener('change', function (e) {
            handlePhotoUpload(e.target.files[0]);
        });

        // Drag and drop
        photoUploadArea.addEventListener('dragover', function (e) {
            e.preventDefault();
            photoUploadArea.classList.add('dragover');
        });

        photoUploadArea.addEventListener('dragleave', function (e) {
            e.preventDefault();
            photoUploadArea.classList.remove('dragover');
        });

        photoUploadArea.addEventListener('drop', function (e) {
            e.preventDefault();
            photoUploadArea.classList.remove('dragover');

            const file = e.dataTransfer.files[0];
            if (file && file.type.startsWith('image/')) {
                photoInput.files = e.dataTransfer.files;
                handlePhotoUpload(file);
            }
        });

        // Remove photo
        if (removePhotoBtn) {
            removePhotoBtn.addEventListener('click', function () {
                photoInput.value = '';
                previewImage.style.display = 'none';
                previewImage.src = '';
                photoPreview.classList.remove('has-image');
                removePhotoBtn.style.display = 'none';
                document.querySelector('.photo-placeholder').style.display = 'block';
            });
        }
    }

    function handlePhotoUpload(file) {
        if (!file) return;

        // Validate file type
        if (!file.type.startsWith('image/')) {
            alert('Please upload an image file');
            return;
        }

        // Validate file size (5MB)
        if (file.size > 5 * 1024 * 1024) {
            alert('File size must be less than 5MB');
            return;
        }

        // Preview image
        const reader = new FileReader();
        reader.onload = function (e) {
            previewImage.src = e.target.result;
            previewImage.style.display = 'block';
            photoPreview.classList.add('has-image');
            removePhotoBtn.style.display = 'block';
            document.querySelector('.photo-placeholder').style.display = 'none';
        };
        reader.readAsDataURL(file);
    }

});

// Location Autocomplete API
document.addEventListener("DOMContentLoaded", () => {

    const inputs = document.querySelectorAll(".location-autocomplete");

    inputs.forEach(input => {
        const results = input.closest("form")?.querySelector(".location-results");


        if (!results || !results.classList.contains("location-results")) return;

        let debounceTimer;

        input.addEventListener("input", () => {
            clearTimeout(debounceTimer);
            const query = input.value.trim();

            if (query.length < 3) {
                results.innerHTML = "";
                return;
            }

            debounceTimer = setTimeout(() => {
                fetch(`https://nominatim.openstreetmap.org/search?format=json&q=${encodeURIComponent(query)}&addressdetails=1&countrycodes=za&limit=5`)
                    .then(res => res.json())
                    .then(data => {
                        results.innerHTML = data.map(p => {

                            const city =
                                p.address.city ||
                                p.address.town ||
                                p.address.village ||
                                p.address.suburb ||
                                "";

                            const province = p.address.state || "";

                            const label = `${city}${province ? ", " + province : ""}`;

                            return `
                                <li data-name="${label}">
                                    ${label}
                                </li>
                            `;
                        }).join("");
                    })
                    .catch(() => {
                        results.innerHTML = "";
                    });
            }, 400);
        });

        results.addEventListener("click", (e) => {
            const li = e.target.closest("li");
            if (!li) return;

            input.value = li.dataset.name;
            results.innerHTML = "";
        });

        document.addEventListener("click", (e) => {
            if (!input.contains(e.target) && !results.contains(e.target)) {
                results.innerHTML = "";
            }
        });
    });
});


