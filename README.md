# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
1. In class, I spent a lot of time looking over the Google Draw to understand how I would implement things before managing to complete the player script.
2. A problem I had was that when I started the game, I couldn't move or interact with the environment. First, I checked my movement code which seemed correct and so then I went to the inspector and went through the components on the player. There, I noticed that although I had my Rigidbody defined in my code, it wasn't in the inspector and so I added the component. I tested again and was now able to land on the floor but not move. Going back through the code again, I realized I had only done Rigidbody and not Rigidbody2D and when I figured that out, I was able to complete it and make it work.
### Milestone 2
1. In class, I was able to implement the Rarity enum and the programming for the points but I was unable to edit the project too much because I forgot to push the changes I made earlier today to my Github.
2. A common problem I ran into over the course of the assignment was remembering to turn something into a prefab rather than just having it as an object. For instance, my Explode() method only ran once when I first implemented it and I was confused since there were no outright errors in my code. I next ran a game with the console opened and discovered that it was attempting to access something that didn't exist. Since I had programmed it for the explosion to be destroyed at that point, I realized that my Initialize() method was initializing already hidden gameobjects. I needed to make it so that the game would create fresh copies and, using similar methods as I used to create list items, I turned it into a prefab and re-plugged it in and it worked. (With the playtests the mushroom and beer shows up on my build on the left so I'm not sure what's happening there but I fixed points counting for 2.)

## Playtesting Reports
### Milestone 1
#### Report 1
TODO.

#### Report 2
TODO.

### Milestone 2
#### Report 1
Hello! I like the approach of making it outdoors, and everything seems to work according to the rubric. However, the beer is stuck inside the tilemap and I can't find the mushroom anywhere. Other than that everything seems to be in place :D

#### Report 2
a couple of issues i found, mostly related to items: items are being counted for points twice, and the mushroom is stuck out of bounds inside of the leftmost building. fix some of these minor issues and you should be good to go

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)
