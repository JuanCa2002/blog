window.observerElement = (elementId, dotnetHelper) => {
    let observer = new IntersectionObserver((entries) => {
        if (entries[0].isIntersecting) {
            dotnetHelper.invokeMethodAsync("LoadMoreElements");
        }
    });

    let element = document.getElementById(elementId);
    if (element) {
        observer.observe(element);
    }
}