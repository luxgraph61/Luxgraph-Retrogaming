; Luxgraph DOS originals. MIT License, see LICENSE.txt
; nasm -f bin arcade.asm -o ORBIT.COM
; nasm -f bin -DRAIN arcade.asm -o RAIN.COM
bits 16
org 100h
start:
 mov ax,3
 int 10h
 mov ah,1
 mov ch,20h
 int 10h
 mov ax,0b800h
 mov es,ax
 mov word [player],40
 mov word [score],0
 mov byte [lives],3
 mov ah,0
 int 1ah
 mov [seed],dx
reset:
 mov word [row],2
 call random
 mov [target],dx
frame:
 xor ah,ah
 int 1ah
 mov bp,dx
paint:
 xor di,di
 mov ax,1120h
 mov cx,2000
 rep stosw
 mov di,4
 mov si,banner
 mov ah,1eh
 call print
 mov di,112
 mov si,points
 call print
 mov ax,[score]
 mov bx,10
 mov cx,4
 add di,6
digits:
 xor dx,dx
 div bx
 add dl,48
 mov dh,1fh
 mov [es:di],dx
 sub di,2
 loop digits
 mov di,146
 mov cx,3
 mov ax,1c03h
 mov cl,[lives]
 rep stosw
 mov di,160
 mov ax,19cdh
 mov cx,80
 rep stosw
 mov di,3680
 mov cx,80
 rep stosw
 mov di,3856
 mov si,help
 mov ah,1bh
 call print
 mov bx,2
side:
 imul di,bx,160
 mov word [es:di],1bdeh
 mov word [es:di+158],1dddh
 mov ax,bx
 imul ax,ax,23
 add ax,[row]
 xor dx,dx
 mov cx,76
 div cx
 shl dx,1
 add di,dx
 mov word [es:di+4],192eh
 inc bx
 cmp bx,23
 jb side
 imul di,word [row],160
%ifdef RAIN
 mov bx,[target]
 shl bx,1
 mov word [es:di+bx],1e04h
 mov di,3512
 mov ax,3fcdh
 mov cx,9
%else
 mov ax,55b1h
 mov cx,78
 add di,2
 rep stosw
 sub di,170
 mov bx,[target]
 shl bx,1
 add di,bx
 mov ax,1120h
 mov cx,13
 rep stosw
 mov di,3520
 mov ax,1f1eh
 mov cx,1
%endif
 mov bx,[player]
 shl bx,1
 add di,bx
 rep stosw
waitkey:
 mov ah,1
 int 16h
 jz tick
 xor ah,ah
 int 16h
 cmp al,27
 je exit
 cmp al,13
 je start
 cmp ah,4bh
 jne right
 cmp word [player],6
 jbe tick
 sub word [player],2
 jmp paint
right:
 cmp ah,4dh
 jne tick
 cmp word [player],72
 jae tick
 add word [player],2
 jmp paint
tick:
 xor ah,ah
 int 1ah
 sub dx,bp
 cmp dx,2
 jb waitkey
 inc word [row]
 cmp word [row],22
 jb frame
 mov ax,[player]
 sub ax,[target]
%ifdef RAIN
 add ax,4
 cmp ax,8
%else
 add ax,6
 cmp ax,12
%endif
 ja miss
 inc word [score]
 jmp reset
miss:
 dec byte [lives]
 jnz reset
 mov di,1972
 mov si,over
 mov ah,4fh
 call print
again:
 xor ah,ah
 int 16h
 cmp al,13
 je start
 cmp al,27
 jne again
exit:
 mov ax,3
 int 10h
 mov ax,4c00h
 int 21h
random:
 imul ax,word [seed],25173
 add ax,13849
 mov [seed],ax
 xor dx,dx
 mov bx,64
 div bx
 add dx,8
 ret
print:
 lodsb
 test al,al
 jz done
 stosw
 jmp print
done:
 ret
%ifdef RAIN
banner db 'L X   /   DIAMOND RAIN    +    CATTURA I DIAMANTI',0
%else
banner db 'L X   /   ORBIT GATE    +    PASSA NEL VARCO',0
%endif
points db 'PUNTI ',0
help db 'FRECCE  < >   MUOVI       INVIO   RICOMINCIA       ESC   ESCI',0
over db ' FINE PARTITA   INVIO: RIPROVA   ESC: ESCI ',0
player dw 0
target dw 0
row dw 0
seed dw 0
score dw 0
lives db 3

