//Dragging tools
let selectedClothing = null;
let maxZIndex = 1000;

//positioning tools
let sidebarPosY = 150;
let maxClothingLeft = document.querySelector("#sidebar").getBoundingClientRect().right;
let clothingSpacing = 50;
let clothingMargin = document.querySelector("#sidebar").getBoundingClientRect().left;
let lineHeight = 250;

window.onload=function(){
    positionClothes();
    dragging();
}

function setPosition(clothing, clothingLeft, clothingTop){
    clothing.style.left = clothingLeft + "px";
    clothing.style.top = clothingTop + "px";
}

function positionClothes(){
    let doMouseDown = function(e){
        e.preventDefault();
        selectedClothing = e.target;
        selectedClothing.style.zIndex = maxZIndex;
        selectedClothing.style.transform = "scale(1)";
    };

    let allClothing = document.querySelectorAll(".moveable");
    let jeans = document.querySelector(".jeans");
    let sweatpants = document.querySelector(".sweatpants");
    let cSpace = clothingSpacing;
    let cLeft = clothingMargin;
    let cTop = sidebarPosY;
    

    for(let clothing of allClothing){
        jeans.style.transform = "scale(.5)";
        sweatpants.style.transform = "scale(.5)";
        setPosition(clothing, cLeft, cTop);
        let clothingWidth = 100;
        cLeft += clothingWidth + cSpace;
        if(cLeft >= maxClothingLeft){
            cLeft = clothingMargin;
            cTop += lineHeight;
        }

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

function Reset(){
    positionClothes();
}