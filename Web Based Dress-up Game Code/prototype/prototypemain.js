//Clothing lists
let dresses = [];
let pants = [];
let shirts = [];
let skirts = [];

//Physical Apperance lists
let hairstyles = [];
let hairColors = [];
let skinColors = [];

//Accessories
let glasses = [];
let necklaces = [];
let bracelets = [];
let shoes = [];

//Dragging tools
let selectedClothing = null;
let maxZIndex = 1000;

window.onload=function(){
    positionWords();
    dragging();
}

function setPosition(clothing, clothingLeft, clothingTop){
    clothing.style.left = clothingLeft + "px";
    clothing.style.top = clothingTop + "px";
}

function positionWords(){
    let doMouseDown = function(e){
        e.preventDefault();
        selectedClothing = e.target;
        selectedClothing.style.zIndex = maxZIndex;
    };

    let allClothing = document.querySelectorAll(".shirt");

    for(let clothing of allClothing){
        
        clothing.onmousedown = doMouseDown;
    }
}

function dragging(){
    document.onmousemove = function(e){
        e.preventDefault();
        if(selectedClothing){
            let mousePos = getMousePos(document.body, e);

            mousePos.x -= selectedClothing.clientWidth/2;
            mousePos.y -= selectedClothing.clientHeight/2;

            setPosition(selectedClothing, mousePos.x, mousePos.y);
        }
    };

    document.onmouseup = function(e){
        if(selectedClothing){
            selectedClothing.style.zIndex = maxZIndex - 1;
        }
        selectedClothing = null;
    };
}

function getMousePos(parentElement, event){
    let rect = parentElement.getBoundingClientRect();
    return{
        x: event.clientX - rect.left,
        y: event.clientY - rect.top
    };
}