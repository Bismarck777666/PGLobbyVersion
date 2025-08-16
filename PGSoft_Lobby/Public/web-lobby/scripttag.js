function param(key)
{
    if (window.location.href.indexOf('?') >= 0)
    {
        let urlParams = window.location.href.split('?')[1];
        if (urlParams.indexOf(`${key}=`) >= 0)
        {
            let origin = decodeURIComponent(urlParams.split(`${key}=`)[1].split('&')[0].split('#')[0]);
            if (! /^\d{2}/.test(origin) && origin.includes('.')) return origin;
            const shift = window.parseInt(origin.substring(0, 2), 10);
            return origin.substring(2).replace(/[a-zA-Z=]/g, function (char)
            {
                if (char === '=') return '.';
                const charCode = char.charCodeAt(0);
                const base = charCode >= 97 ? 97 : 65;
                const decodedCharCode = ((charCode - base - shift + 26) % 26) + base;
                // console.log(char, charCode, shift, decodedCharCode, String.fromCharCode(decodedCharCode));
                return String.fromCharCode(decodedCharCode);
            });
        }
    }
    return null;
}

function loadScript(src, callback)
{
    const script = document.createElement('script');
    script.type = 'text/javascript';
    script.src = src;
    script.onload = callback;
    script.onerror = () => console.error(`Failed to load script: ${src}`);
    document.head.appendChild(script);
}

function loadScriptsSequentially(scripts, staticUrl, index = 0)
{
    if (index >= scripts.length)
    {
        // console.log('All scripts loaded');
        return;
    }
    const jsFile = scripts[index];
    // console.log(index, `Loading script: ${scriptSrc}`);
    let protocol = location.protocol;
    if (protocol.indexOf('http') < 0) protocol = 'http://';
    let urljs = `${protocol}//${staticUrl}${base}${jsFile}`;
    loadScript(urljs, () => loadScriptsSequentially(scripts, staticUrl, index + 1));
}

var staticUrl = param('or');
var loadArr = [];
var base = '';
window.onload = (e) =>
{
    // &or=public.pg-dev-fe.com/web-lobby/resources
    var metaJs = document.querySelectorAll('meta[name="staticjs"]');
    if (staticUrl)
    {
        // console.log(metaJs.length);
        if (metaJs.length >= 1)
        {
            metaJs.forEach((metaTag) =>
            {
                let content = metaTag.getAttribute('content');
                loadArr.push(content);
            });
        }
        // console.log(loadArr);
        const baseElement = document.querySelector('base');
        if (baseElement) base = baseElement.getAttribute('href').replace(/\/$/, '');
        if (param('base')) base = param('base');
        // console.warn(base);
        loadScriptsSequentially(loadArr, staticUrl);
    }
    /* eslint-disable */
    if (! /log=true/.test(window.location) && localStorage.getItem('active-eruda') !== 'true') return;
    var script = document.createElement('script');
    script.src = "//cdn.jsdelivr.net/npm/eruda";
    document.body.appendChild(script);
    script.onload = function ()
    {
        eruda.init({tool: ['console', 'elements', 'network', 'info', 'sources', 'resource']});
        eruda.position({x: -1, y: -1});
    };
    /* eslint-disable */
};
