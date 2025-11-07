document.addEventListener('DOMContentLoaded', function() {
    initializeCategoryFiltering();
});

function initializeCategoryFiltering() {
    const categoryLinks = document.querySelectorAll('.category-link');
    
    categoryLinks.forEach(link => {
        link.addEventListener('click', function(e) {
            e.preventDefault();
            const selectedCategory = this.getAttribute('data-category');
            
            const url = new URL(window.location.href);
            url.searchParams.set('category', selectedCategory);
            window.location.href = url.toString();
        });
    });
}

